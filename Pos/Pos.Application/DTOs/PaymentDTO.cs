using Pos.Domain.Enums;

namespace Pos.Application.DTOs;

public sealed record PaymentDto(
    Guid Id,
    PaymentType PaymentType,
    decimal Amount,
    string? RefNo,
    DateTime CreatedAt
);
