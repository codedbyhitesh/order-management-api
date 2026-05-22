using OrderManagement.Application.DTOs;

namespace OrderManagement.Application.Interfaces;

public interface IOrderService
{
    Task<OrderResponse> CreateAsync(CreateOrderRequest request);
    Task<IEnumerable<OrderResponse>> GetMyOrdersAsync();
    Task<OrderResponse?> GetByIdAsync(Guid id);
    Task<IEnumerable<OrderResponse>> GetAllAsync();
    Task<OrderResponse> UpdateStatusAsync(Guid id, UpdateOrderStatusRequest request);
}
