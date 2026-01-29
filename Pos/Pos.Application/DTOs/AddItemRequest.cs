namespace Pos.Application.DTOs;

public sealed record AddItemRequest(
    Guid ProductId,
    int Qty,
    string? Note,
    bool IsGift,
    decimal Discount
);
