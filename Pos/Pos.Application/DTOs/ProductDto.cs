using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pos.Application.DTOs
{
    public sealed record ProductDto(
     Guid Id,
     Guid CategoryId,
     string Name,
     decimal Price,
     decimal VatRate,
     string? Barcode,
     string? ImageUrl);
}
