namespace OrderService.Events;

public record InventoryReservedEvent
{
    public int OrderId { get; init; }
    public DateTime ReservedAt { get; init; }
}
