using Infrastructure.Features.LookupsDTO;
using Infrastructure.Features.OrderManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public interface IOrderService
    {
        Task<int> CreateOrderAsync(CreateOrderDTO dto, int? OrderId);
        Task<List<OrderDTO>> GetListOrder();
        Task<List<ListOrderItemsDTO>> GetOrderItemsByOrderId(int orderId);
    }
}
