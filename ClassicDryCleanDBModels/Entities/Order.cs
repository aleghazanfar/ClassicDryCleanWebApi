using DataBaseModels.Common;
using DataBaseModels.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseModels.Entities
{
    public class Order : BaseEntity
    {
        public string InvoiceNo { get; set; } = string.Empty;

        public int CustomerId { get; set; }

        public int BranchId { get; set; }

        public DateTime OrderDate { get; set; }

        public DateTime DeliveryDate { get; set; }

        public decimal SubTotal { get; set; }
        public decimal Discount { get; set; }
        public decimal GrandTotal { get; set; }
        public string? PaymentMethod { get; set; }

        public decimal AdvanceAmount { get; set; }



        public decimal BalanceDue { get; set; }
        public string? PaymentStatus{ get; set; }
        public OrderStatus OrderStatus { get; set; }
        public string? SpecialNotes { get; set; }


    }
}
