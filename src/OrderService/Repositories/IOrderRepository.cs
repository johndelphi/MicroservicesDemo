using OrderService.Models;

namespace OrderService.Repositories;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(int id);
    Task<IEnumerable<Order>> GetAllAsync();
    Task<Order> CreateAsync(Order order);
    Task<bool> UpdateStatusAsync(int orderId, OrderStatus status);
}
