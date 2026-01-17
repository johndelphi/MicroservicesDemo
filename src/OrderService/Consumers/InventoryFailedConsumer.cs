using MassTransit;
using OrderService.Events;
using OrderService.Models;
using OrderService.Repositories;

namespace OrderService.Consumers;

public class InventoryFailedConsumer : IConsumer<InventoryFailedEvent>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ILogger<InventoryFailedConsumer> _logger;

    public InventoryFailedConsumer(
        IOrderRepository orderRepository,
        ILogger<InventoryFailedConsumer> logger)
    {
        _orderRepository = orderRepository;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<InventoryFailedEvent> context)
    {
        var message = context.Message;
        _logger.LogWarning("Received InventoryFailedEvent for order {OrderId}. Reason: {Reason}",
            message.OrderId, message.Reason);

        // Update order status to Failed
        var success = await _orderRepository.UpdateStatusAsync(message.OrderId, OrderStatus.Failed);

        if (success)
        {
            _logger.LogInformation("Order {OrderId} status updated to Failed", message.OrderId);
        }
        else
        {
            _logger.LogWarning("Failed to update order {OrderId} - order not found", message.OrderId);
        }
    }
}
