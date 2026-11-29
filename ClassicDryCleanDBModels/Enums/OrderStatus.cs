using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseModels.Enums
{
    public enum OrderStatus
    {
        Created = 1,
        InProcess = 2,
        ReadyPickup = 3,
        Pending = 4,
        Completed = 5,
    }
}
