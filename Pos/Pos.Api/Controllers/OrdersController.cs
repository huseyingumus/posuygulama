using Microsoft.AspNetCore.Mvc;
using Pos.Application.DTOs;
using Pos.Application.Interfaces;

namespace Pos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;
    public OrdersController(IOrderService orders) => _orders = orders;

    [HttpGet("open")]
    public async Task<IActionResult> GetOpen(CancellationToken ct)
        => Ok(await _orders.GetOpenOrdersAsync(ct));

    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderRequest req, CancellationToken ct)
        => Ok(await _orders.CreateOrderAsync(req, ct));

    [HttpPost("{orderId:guid}/items")]
    public async Task<IActionResult> AddItem(Guid orderId, AddItemRequest req, CancellationToken ct)
        => Ok(await _orders.AddItemAsync(orderId, req, ct));

    [HttpPost("{orderId:guid}/pay")]
    public async Task<IActionResult> Pay(Guid orderId, PaymentRequest req, CancellationToken ct)
        => Ok(await _orders.PayAndCloseAsync(orderId, req, ct));
}
