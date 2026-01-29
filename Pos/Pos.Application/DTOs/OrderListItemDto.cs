using Pos.Domain.Enums;

namespace Pos.Application.DTOs;

public sealed record OrderListItemDto(
    Guid Id,
    long OrderNo,
    OrderType OrderType,
    OrderStatus Status,
    decimal Total,
    string? AreaName,
    string? TableName,
    DateTime CreatedAt
);
