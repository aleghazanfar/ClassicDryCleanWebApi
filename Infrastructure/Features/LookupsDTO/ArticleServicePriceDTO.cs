using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Features.LookupsDTO
{

    public class ArticleServicePriceDTO
    {
        public int Id { get; set; }
        [Range(1, int.MaxValue)]
        public int? CategoryId { get; set; }

        [Range(1, int.MaxValue)]
        public int ArticleId { get; set; }

        [Range(1, int.MaxValue)]
        public int ServiceId { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999.99")]
        public decimal Price { get; set; }

        public bool IsLocked { get; set; } = true;

        public bool IsActive { get; set; } = true;

        // Display properties for the management table
        public string CategoryName { get; set; } = string.Empty;

        public string ArticleName { get; set; } = string.Empty;

        public string ServiceName { get; set; } = string.Empty;
    }
}
