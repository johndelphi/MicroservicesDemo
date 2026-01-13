namespace OrderService.Events;

public record InventoryFailedEvent
{
    public int OrderId { get; init; }
    public string Reason { get; init; } = string.Empty;
}
