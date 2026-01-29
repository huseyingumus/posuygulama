namespace Pos.Application.DTOs;

public sealed record OrderItemDto(
    Guid Id,
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    int Qty,
    bool IsGift,
    decimal Discount,
    decimal LineTotal,
    string? Note
);
