using Laboratory_7.Models;
namespace Laboratory_7_.Services;

public interface IOrderItemsService
{
    Task<List<OrderItem>> GetByOrderAsync(Guid orderId);
    Task<OrderItem?> GetByIdAsync(Guid orderId, Guid pizzaId);
    Task AddAsync(OrderItem item);
    Task UpdateAsync(OrderItem item);
    Task DeleteAsync(Guid orderId, Guid pizzaId);
}