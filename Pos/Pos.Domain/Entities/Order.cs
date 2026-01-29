using Pos.Domain.Entities;
using Pos.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pos.Domain.Entities
{
    public sealed class Order : BaseEntity
    {
        public long OrderNo { get; set; }               // şube bazlı üretilebilir
        public OrderType OrderType { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Open;

        public string Note { get; set; }

        // Masa zorunlu değil: null olabilir
        public string AreaName { get; set; }
        public string TableName { get; set; }

        public decimal SubTotal { get; set; }
        public decimal Total { get; set; }

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
