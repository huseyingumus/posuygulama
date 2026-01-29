using Pos.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pos.Domain.Entities
{
    public sealed class OrderItem : BaseEntity
    {
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = default;

        public Guid ProductId { get; set; }
        public Product Product { get; set; } = default;

        public int Qty { get; set; }
        public decimal UnitPrice { get; set; }

        public decimal Discount { get; set; } // satır indirim
        public bool IsGift { get; set; }
        public string Note { get; set; }

        public bool IsCancelled { get; set; }
        public DateTime? SentToKitchenAt { get; set; }
    }
}
