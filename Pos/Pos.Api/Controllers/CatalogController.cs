using Microsoft.AspNetCore.Mvc;
using Pos.Application.Interfaces;

namespace Pos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CatalogController : ControllerBase
{
    private readonly ICatalogService _catalog;
    public CatalogController(ICatalogService catalog) => _catalog = catalog;

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories(CancellationToken ct)
        => Ok(await _catalog.GetCategoriesAsync(ct));

    [HttpGet("products")]
    public async Task<IActionResult> GetProducts([FromQuery] Guid categoryId, CancellationToken ct)
        => Ok(await _catalog.GetProductsByCategoryAsync(categoryId, ct));
}
