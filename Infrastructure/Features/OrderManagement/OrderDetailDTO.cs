using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Features.OrderManagement
{
    public class OrderDetailDTO
    {
        public int CategoryId { get; set; }
        public int ArticleId { get; set; }


        public int ServiceId { get; set; }

        public string Unit { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal Amount { get; set; }
    }
    public class ListOrderItemsDTO
    {
        public int Id { get; set; }
        public string? Category { get; set; }
        public string? Article { get; set; }
        public string? Service { get; set; }
        public string? Unit { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal Amount { get; set; }

    }
}
