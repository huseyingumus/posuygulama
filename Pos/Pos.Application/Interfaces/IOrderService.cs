using Pos.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pos.Application.Interfaces
{
    public interface IOrderService
    {
        Task<OrderDto> CreateOrderAsync(CreateOrderRequest req, CancellationToken ct);
        Task<OrderDto> AddItemAsync(Guid orderId, AddItemRequest req, CancellationToken ct);
        Task<OrderDto> PayAndCloseAsync(Guid orderId, PaymentRequest req, CancellationToken ct);
        Task<List<OrderDto>> GetOpenOrdersAsync(CancellationToken ct);
    }
}
