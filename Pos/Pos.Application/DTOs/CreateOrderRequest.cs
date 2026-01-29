using Pos.Domain.Enums;

namespace Pos.Application.DTOs;

public sealed record CreateOrderRequest(
    OrderType OrderType,
    string? AreaName,
    string? TableName,
    string? Note,
    IReadOnlyList<CreateOrderItemRequest> Items
);
