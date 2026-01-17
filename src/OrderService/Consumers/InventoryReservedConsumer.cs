using MassTransit;
using OrderService.Events;
using OrderService.Models;
using OrderService.Repositories;

namespace OrderService.Consumers;

public class InventoryReservedConsumer : IConsumer<InventoryReservedEvent>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ILogger<InventoryReservedConsumer> _logger;

    public InventoryReservedConsumer(
        IOrderRepository orderRepository,
        ILogger<InventoryReservedConsumer> logger)
    {
        _orderRepository = orderRepository;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<InventoryReservedEvent> context)
    {
        var message = context.Message;
        _logger.LogInformation("Received InventoryReservedEvent for order {OrderId}", message.OrderId);

        // Update order status to InventoryReserved
        var success = await _orderRepository.UpdateStatusAsync(message.OrderId, OrderStatus.InventoryReserved);

        if (success)
        {
            _logger.LogInformation("Order {OrderId} status updated to InventoryReserved", message.OrderId);
        }
        else
        {
            _logger.LogWarning("Failed to update order {OrderId} - order not found", message.OrderId);
        }
    }
}
