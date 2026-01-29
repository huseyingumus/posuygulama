namespace Pos.Application.DTOs;

public sealed record CreateOrderItemRequest(
    Guid ProductId,
    int Qty,
    string? Note,
    bool IsGift,
    decimal Discount
);
