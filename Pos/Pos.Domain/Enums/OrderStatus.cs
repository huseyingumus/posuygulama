using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pos.Domain.Enums
{
    public enum OrderStatus
    {
        Open = 1,
        Preparing = 2,
        Ready = 3,
        OnTheWay = 4,
        Delivered = 5,
        Closed = 6,
        Cancelled = 7
    }
}
