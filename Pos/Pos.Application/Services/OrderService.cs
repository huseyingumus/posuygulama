using Microsoft.EntityFrameworkCore;
using Pos.Application.DTOs;
using Pos.Data;
using Pos.Domain;
using Pos.Domain.Entities;
using Pos.Domain.Enums;
using System.Linq;

namespace Pos.Application.Services;

public sealed class OrderService
{
    private readonly PosDbContext _db;
    public OrderService(PosDbContext db) => _db = db;

    public async Task<OrderDto> CreateAsync(CreateOrderRequest req)
    {
        var orderNo = await NextOrderNoAsync();

        var order = new Order
        {
            Id = Guid.NewGuid(),
            OrderNo = orderNo,
            OrderType = req.OrderType,
            Status = OrderStatus.Open,
            AreaName = req.AreaName,
            TableName = req.TableName,
            Note = req.Note
        };

        // Items varsa ekle
        foreach (var i in req.Items)
        {
            var p = await _db.Products.AsNoTracking()
                .FirstAsync(x => x.Id == i.ProductId);

            order.Items.Add(new OrderItem
            {
                Id = Guid.NewGuid(),
                ProductId = p.Id,
                Qty = i.Qty,
                UnitPrice = p.Price,
                Discount = i.Discount,
                IsGift = i.IsGift,
                Note = i.Note ?? ""
            });
        }

        Recalc(order);

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        return await GetDtoAsync(order.Id);
    }

    public async Task<OrderDto> AddItemAsync(Guid orderId, AddItemRequest req)
    {
        var order = await _db.Orders
            .Include(x => x.Items)
            .FirstAsync(x => x.Id == orderId);

        if (order.Status != OrderStatus.Open)
            throw new InvalidOperationException("Kapalı siparişe ürün eklenemez.");

        var p = await _db.Products.AsNoTracking()
            .FirstAsync(x => x.Id == req.ProductId);

        // Aynı ürün + iptal değil + gift aynı + unit price aynı + discount aynı + note aynı => Qty arttır
        var existing = order.Items.FirstOrDefault(x =>
            !x.IsCancelled &&
            x.ProductId == req.ProductId &&
            x.IsGift == req.IsGift &&
            x.UnitPrice == p.Price &&
            x.Discount == req.Discount &&
            x.Note == (req.Note ?? ""));

        if (existing is not null)
            existing.Qty += req.Qty;
        else
            order.Items.Add(new OrderItem
            {
                Id = Guid.NewGuid(),
                OrderId = orderId,
                ProductId = p.Id,
                Qty = req.Qty,
                UnitPrice = p.Price,
                Discount = req.Discount,
                IsGift = req.IsGift,
                Note = req.Note ?? ""
            });

        Recalc(order);
        await _db.SaveChangesAsync();

        return await GetDtoAsync(order.Id);
    }

    public async Task<OrderDto> PayAsync(Guid orderId, PaymentRequest req)
    {
        var order = await _db.Orders
            .Include(x => x.Items)
            .Include(x => x.Payments)
            .FirstAsync(x => x.Id == orderId);

        if (order.Status != OrderStatus.Open)
            throw new InvalidOperationException("Kapalı siparişe ödeme alınamaz.");

        // ödeme ekle
        order.Payments.Add(new Payment
        {
            Id = Guid.NewGuid(),
            OrderId = orderId,
            PaymentType = req.PaymentType,
            Amount = req.Amount,
            RefNo = req.RefNo,
            CreatedAt = DateTime.UtcNow
        });

        // total'ı güncelle
        Recalc(order);

      var paid = order.Payments.Sum(x => x.Amount);

if (paid >= order.Total)
{
    order.Status = OrderStatus.Closed;
}

        await _db.SaveChangesAsync();
        return await GetDtoAsync(order.Id);
    }

    public async Task<List<OrderDto>> GetOpenAsync()
    {
        // performans: önce id çek, sonra detay map
        var ids = await _db.Orders.AsNoTracking()
            .Where(x => x.Status == OrderStatus.Open)
            .OrderByDescending(x => x.OrderNo)
            .Select(x => x.Id)
            .Take(200)
            .ToListAsync();

        var list = new List<OrderDto>(ids.Count);
        foreach (var id in ids)
            list.Add(await GetDtoAsync(id));

        return list;
    }
    public async Task<List<OrderListItemDto>> GetOpenListAsync()
    {
        return await _db.Orders.AsNoTracking()
            .Where(x => x.Status != OrderStatus.Closed && x.Status != OrderStatus.Cancelled)
            .OrderByDescending(x => x.OrderNo)
            .Select(x => new OrderListItemDto(
                x.Id,
                x.OrderNo,
                x.OrderType,
                x.Status,
                x.Total,
                x.AreaName,
                x.TableName,
                x.CreatedAt
            ))
            .Take(300)
            .ToListAsync();
    }

    public Task<OrderDto> GetAsync(Guid id) => GetDtoAsync(id);

    // --- helpers ---

    private static void Recalc(Order order)
    {
        var activeItems = order.Items.Where(x => !x.IsCancelled).ToList();

        order.SubTotal = activeItems.Sum(x => x.UnitPrice * x.Qty);

        order.Total = activeItems.Sum(x =>
        {
            if (x.IsGift) return 0m;
            return (x.UnitPrice * x.Qty) - x.Discount;
        });
    }

    private async Task<long> NextOrderNoAsync()
    {
        var last = await _db.Orders.AsNoTracking()
            .OrderByDescending(x => x.OrderNo)
            .Select(x => (long?)x.OrderNo)
            .FirstOrDefaultAsync();

        return (last ?? 1000) + 1;
    }

    private async Task<OrderDto> GetDtoAsync(Guid orderId)
    {
        var o = await _db.Orders.AsNoTracking()
            .Include(x => x.Items).ThenInclude(i => i.Product)
            .Include(x => x.Payments)
            .FirstAsync(x => x.Id == orderId);

        // 1) Items DTO listesi
        var items = o.Items
            .Where(i => !i.IsCancelled)
            .Select(i => new OrderItemDto(
                i.Id,
                i.ProductId,
                i.Product.Name,
                i.UnitPrice,
                i.Qty,
                i.IsGift,
                i.Discount,
                i.IsGift ? 0m : (i.UnitPrice * i.Qty) - i.Discount,
                i.Note
            ))
            .ToList();

        // 2) Toplam indirim
        var discountTotal = o.Items
            .Where(i => !i.IsCancelled)
            .Sum(i => i.Discount);

        // 3) Ödenen / Kalan
        var paidTotal = o.Payments.Sum(p => p.Amount);
        var remaining = Math.Max(0m, o.Total - paidTotal);

        // 4) OrderDto (named args ile)
        return new OrderDto(
            Id: o.Id,
            OrderNo: o.OrderNo,
            OrderType: o.OrderType,
            Status: o.Status,
            SubTotal: o.SubTotal,
            DiscountTotal: discountTotal,
            Total: o.Total,
            PaidTotal: paidTotal,
            Remaining: remaining,
            AreaName: o.AreaName,
            TableName: o.TableName,
            Note: o.Note,
            CreatedAt: o.CreatedAt, // BaseEntity'de yoksa DateTime.UtcNow yaz
            Items: items
        );
    }

}
