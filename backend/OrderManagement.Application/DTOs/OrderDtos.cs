using OrderManagement.Domain.Enums;

namespace OrderManagement.Application.DTOs;
public sealed record OrderItemInput(string? ProductName, int Quantity, decimal UnitPrice);

public sealed record OrderItemDto(Guid Id, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);

public sealed record OrderListItemDto(
    Guid Id,
    string OrderNumber,
    string CustomerName,
    DateTimeOffset CreatedAt,
    OrderStatus Status,
    int ItemsCount,
    decimal TotalAmount);

public sealed record OrderDetailsDto(
    Guid Id,
    string OrderNumber,
    string CustomerName,
    DateTimeOffset CreatedAt,
    OrderStatus Status,
    decimal TotalAmount,
    IReadOnlyList<OrderItemDto> Items);
