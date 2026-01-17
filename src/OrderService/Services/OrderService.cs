using MassTransit;
using OrderService.Endpoints;
using OrderService.Events;
using OrderService.Models;
using OrderService.Repositories;

namespace OrderService.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        IOrderRepository orderRepository,
        IPublishEndpoint publishEndpoint,
        ILogger<OrderService> logger)
    {
        _orderRepository = orderRepository;
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    public async Task<Order> CreateOrderAsync(CreateOrderRequest request)
    {
        _logger.LogInformation("Creating order for customer: {CustomerName}", request.CustomerName);

        // Validate request
        if (!request.Items.Any())
        {
            throw new InvalidOperationException("Order must contain at least one item");
        }

        // Calculate total amount
        var totalAmount = request.Items.Sum(item => item.Quantity * item.UnitPrice);

        // Create order entity
        var order = new Order
        {
            CustomerName = request.CustomerName,
            CustomerEmail = request.CustomerEmail,
            OrderDate = DateTime.UtcNow,
            TotalAmount = totalAmount,
            Status = OrderStatus.Pending,
            Items = request.Items.Select(item => new OrderItem
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            }).ToList()
        };

        // Save order to database
        var createdOrder = await _orderRepository.CreateAsync(order);

        _logger.LogInformation("Order {OrderId} created successfully", createdOrder.Id);

        // Publish OrderCreatedEvent to RabbitMQ
        var orderCreatedEvent = new OrderCreatedEvent
        {
            OrderId = createdOrder.Id,
            CustomerName = createdOrder.CustomerName,
            Items = createdOrder.Items.Select(item => new OrderItemDto
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            }).ToList(),
            CreatedAt = createdOrder.OrderDate
        };

        await _publishEndpoint.Publish(orderCreatedEvent);
        _logger.LogInformation("Published OrderCreatedEvent for order {OrderId}", createdOrder.Id);

        return createdOrder;
    }
}
