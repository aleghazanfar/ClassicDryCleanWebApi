using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Features.OrderManagement
{
    
    public class CreateOrderDTO
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string WhatsAppNumber { get; set; }
        //public string Address { get; set; }

        public int BranchId { get; set; }
        public DateTime OrderDate { get; set; }

        public DateTime DeliveryDate { get; set; }
        public decimal SubTotal { get; set; }

        public decimal Discount { get; set; }
        public decimal GrandTotal { get; set; }
        public string? PaymentMethod { get; set; }

        public decimal AdvancePayment { get; set; }
        public decimal BalanceDue { get; set; }
        public string? PaymentStatus { get; set; }
        public string? SpecialNotes { get; set; }
        public List<OrderDetailDTO> Items { get; set; } = new();


    }
}
