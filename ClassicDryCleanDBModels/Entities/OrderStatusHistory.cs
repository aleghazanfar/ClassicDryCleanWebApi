using DataBaseModels.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseModels.Entities
{
    public class OrderStatusHistory
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public OrderStatus? FromStatus { get; set; }

        public OrderStatus ToStatus { get; set; }

        public DateTime ChangedAt { get; set; }

        public string? ChangedBy { get; set; }

        public string? Remarks { get; set; }

    }
}
