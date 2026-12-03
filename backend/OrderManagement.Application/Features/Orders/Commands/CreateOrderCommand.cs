using OrderManagement.Application.Abstractions;
using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Validators;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Features.Orders.Commands;

public sealed record CreateOrderCommand(string? CustomerName, IReadOnlyList<OrderItemInput?>? Items);

public sealed class CreateOrderCommandHandler(
    IAppDbContext db,
    IOrderNumberGenerator orderNumbers,
    TimeProvider timeProvider)
{
    public async Task<Guid> HandleAsync(
        CreateOrderCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var (customerName, items) = OrderInputValidator.ValidateAndMap(command.CustomerName, command.Items);

        var orderNumber = await orderNumbers.NextAsync(cancellationToken);
        var order = Order.Create(orderNumber, customerName, timeProvider.GetUtcNow(), items);

        db.Orders.Add(order);
        await db.SaveChangesAsync(cancellationToken);

        return order.Id;
    }
}