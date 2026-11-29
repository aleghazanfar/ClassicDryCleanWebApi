using DataBaseModels.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseModels.Entities
{
    public class OrderDetail : BaseEntity
    {
        public int OrderId { get; set; }
        public int CategoryId { get; set; }

        public int ArticleId { get; set; }

        public int ServiceId { get; set; }
        public string Unit { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal Amount { get; set; }


    }
}
