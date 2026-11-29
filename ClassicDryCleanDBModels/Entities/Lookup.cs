using DataBaseModels.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseModels.Entities
{
    public class Lookup
    {

        public int Id { get; set; }


        public int? ParentId { get; set; }

        public string Name { get; set; } = string.Empty;

        public LookUpTypes LookUpType { get; set; }


        // Controls whether this lookup is available for selection
        public bool IsActive { get; set; } = true;

        // Controls display order in dropdowns
        public int SortOrder { get; set; }




    }
}
