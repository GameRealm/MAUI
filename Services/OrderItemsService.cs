using Laboratory_7.Models;
using Laboratory_7.Data;
using Microsoft.EntityFrameworkCore;
namespace Laboratory_7_.Services;

public class OrderItemsService : IOrderItemsService
{
    private readonly DbPizzeria _db;

    public OrderItemsService(DbPizzeria db) => _db = db;
    

    public async Task<List<OrderItem>> GetByOrderAsync(Guid orderId)
    {
        return await _db.OrderItems.Include(oi => oi.Pizza).Where(oi => oi.OrderId == orderId).ToListAsync();
    }

    public async Task<OrderItem?> GetByIdAsync(Guid orderId, Guid pizzaId)
    {
        return await _db.OrderItems.Include(oi => oi.Pizza).FirstOrDefaultAsync(oi => oi.OrderId == orderId && oi.PizzaId == pizzaId);
    }

    public async Task AddAsync(OrderItem item)
    {
        _db.OrderItems.Add(item);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(OrderItem item)
    {
        _db.OrderItems.Update(item);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid orderId, Guid pizzaId)
    {
        var existing = await _db.OrderItems.FirstOrDefaultAsync(oi => oi.OrderId == orderId && oi.PizzaId == pizzaId);

        if (existing != null)
        {
            _db.OrderItems.Remove(existing);
            await _db.SaveChangesAsync();
        }
    }
}