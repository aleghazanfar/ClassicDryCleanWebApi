using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Features.OrderManagement
{
    public class CustomerDTO
    {
        public int Id { get; set; }

        public string CustomerCode { get; set; }

        public string CustomerName { get; set; }

        public string Phone { get; set; }

        public string WhatsAppNumber { get; set; }

        public string Email { get; set; }

        public string Address { get; set; }
    }
}
