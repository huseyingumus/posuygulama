using Microsoft.EntityFrameworkCore;
using Pos.Application.DTOs;
using Pos.Application.Interfaces;
using Pos.Data;

namespace Pos.Infrastructure.Services;

public sealed class CatalogService : ICatalogService
{
    private readonly PosDbContext _db;
    public CatalogService(PosDbContext db) => _db = db;

    public async Task<List<CategoryDto>> GetCategoriesAsync(CancellationToken ct)
    {
        return await _db.Categories.AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.SortOrder)
            .Select(x => new CategoryDto(x.Id, x.Name, x.SortOrder))
            .ToListAsync(ct);
    }

    public async Task<List<ProductDto>> GetProductsByCategoryAsync(Guid categoryId, CancellationToken ct)
    {
        return await _db.Products.AsNoTracking()
            .Where(x => x.IsActive && x.CategoryId == categoryId)
            .OrderBy(x => x.Name)
            .Select(x => new ProductDto(x.Id, x.CategoryId, x.Name, x.Price, x.VatRate, x.Barcode, x.ImageUrl))
            .ToListAsync(ct);
    }
}
