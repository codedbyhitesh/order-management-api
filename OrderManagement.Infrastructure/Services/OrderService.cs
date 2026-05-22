using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;
using OrderManagement.Infrastructure.Data;

namespace OrderManagement.Infrastructure.Services;

public class OrderService : IOrderService
{
    private readonly AppDbContext _db;
    private readonly ITenantContext _tenant;
    private readonly IHttpContextAccessor _http;

    public OrderService(AppDbContext db, ITenantContext tenant, IHttpContextAccessor http)
    {
        _db = db;
        _tenant = tenant;
        _http = http;
    }

    private Guid CurrentUserId => Guid.Parse(
        _http.HttpContext!.User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<OrderResponse> CreateAsync(CreateOrderRequest request)
    {
        using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var order = new Order
            {
                UserId = CurrentUserId,
                TenantId = _tenant.TenantId,
                Status = OrderStatus.Pending,
                OrderItems = new List<OrderItem>()
            };

            decimal total = 0;
            foreach (var item in request.Items)
            {
                var product = await _db.Products.FindAsync(item.ProductId)
                    ?? throw new KeyNotFoundException($"Product {item.ProductId} not found.");

                if (product.Stock < item.Quantity)
                    throw new ArgumentException($"Insufficient stock for {product.Name}.");

                product.Stock -= item.Quantity;
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price,
                    TenantId = _tenant.TenantId
                });
                total += product.Price * item.Quantity;
            }

            order.TotalAmount = total;
            _db.Orders.Add(order);
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return await MapToResponse(order);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<IEnumerable<OrderResponse>> GetMyOrdersAsync()
    {
        var orders = await _db.Orders
            .Include(o => o.OrderItems).ThenInclude(i => i.Product)
            .Where(o => o.UserId == CurrentUserId)
            .ToListAsync();
        return orders.Select(o => MapToResponse(o).Result);
    }

    public async Task<OrderResponse?> GetByIdAsync(Guid id)
    {
        var order = await _db.Orders
            .Include(o => o.OrderItems).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
        return order == null ? null : await MapToResponse(order);
    }

    public async Task<IEnumerable<OrderResponse>> GetAllAsync()
    {
        var orders = await _db.Orders
            .Include(o => o.OrderItems).ThenInclude(i => i.Product)
            .ToListAsync();
        return orders.Select(o => MapToResponse(o).Result);
    }

    public async Task<OrderResponse> UpdateStatusAsync(Guid id, UpdateOrderStatusRequest request)
    {
        var order = await _db.Orders.FindAsync(id)
            ?? throw new KeyNotFoundException("Order not found.");

        if (!Enum.TryParse<OrderStatus>(request.Status, out var newStatus))
            throw new ArgumentException($"Invalid status: {request.Status}");

        // Valid transitions only
        var validTransitions = new Dictionary<OrderStatus, List<OrderStatus>>
        {
            { OrderStatus.Pending,    new() { OrderStatus.Processing, OrderStatus.Cancelled } },
            { OrderStatus.Processing, new() { OrderStatus.Shipped, OrderStatus.Cancelled } },
            { OrderStatus.Shipped,    new() { OrderStatus.Delivered } },
            { OrderStatus.Delivered,  new() },
            { OrderStatus.Cancelled,  new() }
        };

        if (!validTransitions[order.Status].Contains(newStatus))
            throw new ArgumentException($"Cannot transition from {order.Status} to {newStatus}.");

        order.Status = newStatus;
        order.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return await MapToResponse(order);
    }

    private Task<OrderResponse> MapToResponse(Order order)
    {
        var items = order.OrderItems.Select(i => new OrderItemResponse(
            i.ProductId, i.Product?.Name ?? "", i.Quantity, i.UnitPrice)).ToList();
        return Task.FromResult(new OrderResponse(
            order.Id, order.Status.ToString(), order.TotalAmount, order.CreatedAt, items));
    }
}
