using Laboratory_7.Models;
using Laboratory_7.Data;
using Microsoft.EntityFrameworkCore;
namespace Laboratory_7_.Services;

public class OrdersService : IOrdersService
{
    private readonly DbPizzeria _db;

    public OrdersService(DbPizzeria db) => _db = db;
    
    public async Task<List<Order>> GetAllAsync()
    {
        return await _db.Orders.Include(o => o.Customer).Include(o => o.OrderItems).ThenInclude(oi => oi.Pizza).ToListAsync();
    }

    public async Task<Order?> GetByIdAsync(Guid id)
    {
        return await _db.Orders.Include(o => o.Customer).Include(o => o.OrderItems).ThenInclude(oi => oi.Pizza).FirstOrDefaultAsync(o => o.OrderId == id);
    }

    public async Task<Order> CreateAsync(Order order)
    {
        using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            order.OrderId = Guid.NewGuid();
            _db.Orders.Add(order);

            foreach (var item in order.OrderItems)
            {
                item.OrderId = order.OrderId;
                _db.OrderItems.Add(item);
            }

            await _db.SaveChangesAsync(); 
            await transaction.CommitAsync();
            return order;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task UpdateAsync(Order updatedOrder)
    {
        using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            var existingOrder = await _db.Orders.Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.OrderId == updatedOrder.OrderId);

            if (existingOrder == null)
                throw new InvalidOperationException("Замовлення не знайдено");

            existingOrder.OrderDate = updatedOrder.OrderDate;
            _db.OrderItems.RemoveRange(existingOrder.OrderItems);

            foreach (var item in updatedOrder.OrderItems)
            {
                item.OrderId = existingOrder.OrderId;
                _db.OrderItems.Add(item);
            }

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        var existing = await _db.Orders.Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.OrderId == id);

        if (existing != null)
        {
            _db.OrderItems.RemoveRange(existing.OrderItems);
            _db.Orders.Remove(existing);
            await _db.SaveChangesAsync();
        }
    }
}