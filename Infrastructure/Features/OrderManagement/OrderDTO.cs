using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Features.OrderManagement
{
    public class OrderDTO
    {
        public int Id { get; set; }

        public string? InvoiceNo { get; set; }

        public string? CustomerName { get; set; }

        public string? WhatsAppNumber { get; set; }
        public DateTime ReceiveDate { get; set; }

        public DateTime DeliveryDate { get; set; }
         
        public decimal TotalAmount { get; set; }

        public decimal BalanceAmount { get; set; }

        public string? Status { get; set; }

    }
}
