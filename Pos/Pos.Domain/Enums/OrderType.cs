using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pos.Domain.Enums
{
    public enum OrderType
    {
        FastSale = 1,   // hızlı satış
        Table = 2,      // masa/salon
        TakeAway = 3,   // gel-al
        Delivery = 4    // paket/kurye
    }
}
