using DataBaseModels.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseModels.Entities
{
    public class Customer : BaseEntity
    {
        public int Id { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string? WhatsAppNumber { get; set; }

        public string? Email { get; set; }

        public string? Address { get; set; }


    }
}
