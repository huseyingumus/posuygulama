using Pos.Application.DTOs;
using System.Net.Http;
using System.Net.Http.Json;

namespace Pos.App.Services;

public sealed class ApiClient
{
    private readonly HttpClient _http;

    public ApiClient(HttpClient http)
    {
        _http = http;
        _http.Timeout = TimeSpan.FromSeconds(20);
    }

    public async Task<List<CategoryDto>> GetCategoriesAsync()
        => await _http.GetFromJsonAsync<List<CategoryDto>>("api/catalog/categories")
           ?? new();

    public async Task<List<ProductDto>> GetProductsAsync(Guid categoryId)
        => await _http.GetFromJsonAsync<List<ProductDto>>($"api/catalog/products?categoryId={categoryId}")
           ?? new();

    public async Task<OrderDto> CreateOrderAsync(CreateOrderRequest req)
    {
        var res = await _http.PostAsJsonAsync("api/orders", req);
        res.EnsureSuccessStatusCode();
        return (await res.Content.ReadFromJsonAsync<OrderDto>())!;
    }

    public async Task<OrderDto> AddItemAsync(Guid orderId, AddItemRequest req)
    {
        var res = await _http.PostAsJsonAsync($"api/orders/{orderId}/items", req);
        res.EnsureSuccessStatusCode();
        return (await res.Content.ReadFromJsonAsync<OrderDto>())!;
    }

    public async Task<OrderDto> PayAsync(Guid orderId, PaymentRequest req)
    {
        var res = await _http.PostAsJsonAsync($"api/orders/{orderId}/pay", req);
        res.EnsureSuccessStatusCode();
        return (await res.Content.ReadFromJsonAsync<OrderDto>())!;
    }
    public async Task<List<OrderListItemDto>> GetOpenOrdersAsync()
    => await _http.GetFromJsonAsync<List<OrderListItemDto>>("api/orders/open") ?? new();
}
