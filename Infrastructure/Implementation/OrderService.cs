using DataBaseModels.Entities;
using Infrastructure.Data;
using Infrastructure.Features.OrderManagement;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Implementation
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _context;
        private readonly ISequenceService _sequenceService;


        public OrderService(AppDbContext context, ISequenceService sequenceService)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _sequenceService = sequenceService ?? throw new ArgumentNullException(nameof(sequenceService));
        }

        public async Task<List<OrderDTO>> GetListOrder()
        {
           var result= await (from a in _context.Orders
                        join b in _context.Customers on a.CustomerId equals b.Id
                        select new OrderDTO
                        {
                            Id = a.Id,
                            InvoiceNo = a.InvoiceNo,
                            CustomerName = b.CustomerName,
                            WhatsAppNumber=b.WhatsAppNumber,
                            ReceiveDate = a.OrderDate,
                            DeliveryDate = a.DeliveryDate,
                            TotalAmount = a.GrandTotal,
                            BalanceAmount = a.BalanceDue,
                            Status = a.OrderStatus.ToString()
                        }).ToListAsync();
            return result;
        }

        public async Task<int> CreateOrderAsync(CreateOrderDTO dto, int? OrderId)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.Items == null || !dto.Items.Any()) throw new ArgumentException("Order must contain at least one item.", nameof(dto));
            if (dto.BranchId <= 0) throw new ArgumentException("BranchId is required.", nameof(dto));


            var strategy = _context.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                // Generate Invoice Number (assumes sequence service is atomic)
                var sequence = await _sequenceService.GetNextSequenceValueAsync("InvoiceSequence");
                var invoiceNumber = $"CDC-{DateTime.UtcNow:yy}-{sequence:D4}";
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    // Load branch (read-only)
                    var branch = await _context.Branches.AsNoTracking().FirstOrDefaultAsync(b => b.Id == dto.BranchId);
                    if (branch == null)
                    {
                        throw new InvalidOperationException("Branch not found.");
                    }

                    // ======================================================
                    // Find or Create Customer
                    // ======================================================
                    if(dto.WhatsAppNumber == null)
                    {
                        throw new ArgumentException("WhatsAppNumber is required.", nameof(dto));
                    }

                    var customer = await _context.Customers.Where(x => x.WhatsAppNumber == dto.WhatsAppNumber && !x.IsDeleted).FirstOrDefaultAsync();
                    if (customer == null)
                    {
                        // If customer not found by phone number, Add new customer with provided name and phone number
                        customer = new Customer();
                        customer.CreatedOn = DateTime.UtcNow;
                        customer.IsDeleted = false;
                        customer.IsActive= true;
                        _context.Customers.Add(customer);

                    }
                    customer.CustomerName = dto.CustomerName ?? customer.CustomerName;
                    customer.WhatsAppNumber = dto.WhatsAppNumber ?? customer.WhatsAppNumber;
                    _context.SaveChanges(); // Save to get the generated CustomerId for the Order

                    // ======================================================
                    // Find or Create New Order
                    // ======================================================
                   
                    var existingOrder = await _context.Orders.Where(o => o.Id==OrderId).FirstOrDefaultAsync();
                    if(existingOrder== null)
                    {
                        existingOrder = new Order();
                        existingOrder.InvoiceNo = invoiceNumber;
                        existingOrder.CustomerId = customer.Id;
                        existingOrder.BranchId = dto.BranchId;
                        existingOrder.OrderDate = DateTime.UtcNow;
                        existingOrder.CreatedOn = DateTime.UtcNow;
                        existingOrder.IsDeleted = false;
                        existingOrder.IsActive = true;
                        _context.Orders.Add(existingOrder);
                    }

                    existingOrder.DeliveryDate = dto.DeliveryDate;
                    existingOrder.SubTotal = dto.SubTotal;
                    existingOrder.Discount = dto.Discount;
                    existingOrder.GrandTotal = dto.GrandTotal;  
                    existingOrder.PaymentMethod = dto.PaymentMethod;
                    existingOrder.AdvanceAmount = dto.AdvancePayment;
                    existingOrder.BalanceDue = dto.BalanceDue;
                    existingOrder.OrderStatus = DataBaseModels.Enums.OrderStatus.Created;
                    existingOrder.PaymentStatus = dto.PaymentStatus;
                    existingOrder.SpecialNotes = dto.SpecialNotes;
                    existingOrder.CreatedOn = DateTime.UtcNow;
                    _context.SaveChanges(); // Save to get the generated OrderId for the OrderDetails

                    // ======================================================
                    // Find or Create New OrderDetails
                    // ======================================================

                    var details = new List<OrderDetail>(dto.Items.Count);

                    foreach (var item in dto.Items)
                    {
                        if (item.Quantity <= 0) throw new ArgumentException("Item quantity must be greater than zero.", nameof(dto));
                        if (item.UnitPrice < 0) throw new ArgumentException("Item unit price must be non-negative.", nameof(dto));

                        //var amount = item.Quantity * item.UnitPrice;
                        //grossAmount += amount;

                        var detail = new OrderDetail
                        {
                            OrderId = existingOrder.Id,
                            CategoryId = item.CategoryId,
                            ArticleId = item.ArticleId,
                            ServiceId = item.ServiceId,
                            Unit = item.Unit, 
                            Quantity = item.Quantity,
                            UnitPrice = item.UnitPrice,
                            Amount = item.Amount,
                            CreatedOn = DateTime.UtcNow,
                            IsActive = true,
                            IsDeleted = false
                        };

                        details.Add(detail);
                    }

                    _context.OrderDetails.AddRange(details);

                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();


                    return existingOrder.Id;
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }

        public async Task<List<ListOrderItemsDTO>> GetOrderItemsByOrderId(int orderId)
        {
            var orderItems = await (from od in _context.OrderDetails
                                    join c in _context.Lookups on od.CategoryId equals c.Id 
                                    join a in _context.Lookups on od.ArticleId equals a.Id
                                    join s in _context.Lookups on od.ServiceId equals s.Id 
                                    where od.OrderId == orderId && !od.IsDeleted && od.IsActive == true
                                    select new ListOrderItemsDTO
                                    {
                                        Id = od.Id,
                                        Category = c != null ? c.Name : null,
                                        Article = a != null ? a.Name : null,
                                        Service = s != null ? s.Name : null,
                                        Unit = od.Unit,
                                        Quantity = od.Quantity,
                                        UnitPrice = od.UnitPrice,
                                        Amount = od.Amount
                                    }).ToListAsync();
            return orderItems;
        }
    }
}
