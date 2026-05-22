namespace OrderManagement.Application.DTOs;

public record CreateOrderRequest(List<OrderItemRequest> Items);
public record OrderItemRequest(Guid ProductId, int Quantity);
public record OrderResponse(Guid Id, string Status, decimal TotalAmount, DateTime CreatedAt, List<OrderItemResponse> Items);
public record OrderItemResponse(Guid ProductId, string ProductName, int Quantity, decimal UnitPrice);

public record UpdateOrderStatusRequest(string Status);
