using Pos.Domain.Enums;

namespace Pos.Application.DTOs;

public sealed record OrderDto(
    Guid Id,
    long OrderNo,
    OrderType OrderType,
    OrderStatus Status,
    decimal SubTotal,
    decimal DiscountTotal,
    decimal Total,
    decimal PaidTotal,
    decimal Remaining,
    string? AreaName,
    string? TableName,
    string? Note,
    DateTime CreatedAt,
    IReadOnlyList<OrderItemDto> Items
);
