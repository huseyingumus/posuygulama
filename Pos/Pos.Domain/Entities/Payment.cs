using Pos.Domain.Entities;
using Pos.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pos.Domain
{
    public sealed class Payment : BaseEntity
    {
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = default;

        public PaymentType PaymentType { get; set; }
        public decimal Amount { get; set; }
        public string RefNo { get; set; } // slip no vs
        public DateTime PaidAt { get; set; } = DateTime.UtcNow;
    }
}
