using Pos.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pos.Domain.Entities
{
    public sealed class Product : BaseEntity
    {
        public Guid CategoryId { get; set; }
        public Category Category { get; set; } = default;

        public string Name { get; set; } = default;
        public decimal Price { get; set; }
        public decimal VatRate { get; set; } = 10m; // örn 10
        public string Barcode { get; set; }
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
