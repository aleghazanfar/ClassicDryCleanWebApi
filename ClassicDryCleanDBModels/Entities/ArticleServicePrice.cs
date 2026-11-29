using DataBaseModels.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseModels.Entities
{
    public class ArticleServicePrice : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public int ArticleId { get; set; }
        public int ServiceId { get; set; }
        public decimal Price { get; set; }
        // True = price cannot be changed during order entry
        public bool IsLocked { get; set; } = true;
    }
}
