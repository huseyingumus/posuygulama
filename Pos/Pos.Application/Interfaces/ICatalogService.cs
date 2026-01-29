using Pos.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pos.Application.Interfaces
{
    public interface ICatalogService
    {
        Task<List<CategoryDto>> GetCategoriesAsync(CancellationToken ct);
        Task<List<ProductDto>> GetProductsByCategoryAsync(Guid categoryId, CancellationToken ct);
    }
}
