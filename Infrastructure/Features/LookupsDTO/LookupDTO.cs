using DataBaseModels.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Features.LookupsDTO
{


    public class LookupDTO
    {
        public int Id { get; set; }
        public int? ParentId { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [EnumDataType(typeof(LookUpTypes))]
        public LookUpTypes LookUpType { get; set; }

        //[Range(typeof(decimal), "0", "9999999999999999.99")]
        //public decimal Price { get; set; } = 0m;

        public bool IsLocked { get; set; }

        public bool IsActive { get; set; } = true;

        public int SortOrder { get; set; }


}

}
