using OrderService.Models;
using OrderService.Repositories;
using OrderService.Services;

namespace OrderService.Endpoints;

public static class OrderEndpoints
{
    public static void MapOrderEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/orders")
            .WithTags("Orders");

        group.MapGet("/", async (IOrderRepository repo) =>
            {
                var orders = await repo.GetAllAsync();
                return Results.Ok(orders);
            })
            .WithName("GetAllOrders");

        group.MapGet("/{id}", async (int id, IOrderRepository repo) =>
            {
                var order = await repo.GetByIdAsync(id);
                return order is not null ? Results.Ok(order) : Results.NotFound();
            })
            .WithName("GetOrderById");

        group.MapPost("/", async (CreateOrderRequest request, IOrderService orderService) =>
            {
                try
                {
                    var order = await orderService.CreateOrderAsync(request);
                    return Results.Created($"/api/orders/{order.Id}", order);
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
            })
            .WithName("CreateOrder");

        group.MapPatch("/{id}/status", async (int id, OrderStatus status, IOrderRepository repo) =>
            {
                var success = await repo.UpdateStatusAsync(id, status);
                return success ? Results.NoContent() : Results.NotFound();
            })
            .WithName("UpdateOrderStatus");
    }
}

public record CreateOrderRequest
{
    public string CustomerName { get; init; } = string.Empty;
    public string CustomerEmail { get; init; } = string.Empty;
    public List<CreateOrderItemRequest> Items { get; init; } = new();
}

public record CreateOrderItemRequest
{
    public int ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
}
