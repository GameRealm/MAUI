using Laboratory_7.Models;
using Laboratory_7.Data;
using Microsoft.EntityFrameworkCore;
namespace Laboratory_7_.Services;

public class PizzaService : IPizzaService
{
    private readonly DbPizzeria _db;

    public PizzaService(DbPizzeria db) => _db = db;

    public async Task<List<Pizza>> GetAllAsync() => await _db.Pizzas.Where(p => !p.IsDeleted).ToListAsync();

    public async Task<Pizza> CreateAsync(Pizza pizza)
    {
        pizza.PizzaId = Guid.NewGuid();
        _db.Pizzas.Add(pizza);
        await _db.SaveChangesAsync();
        return pizza;
    }

    public async Task<Pizza> UpdateAsync(Pizza pizza)
    {
        _db.Pizzas.Update(pizza);
        await _db.SaveChangesAsync();
        return pizza;
    }

    public async Task DeleteAsync(Guid id)
    {
        var pizza = await _db.Pizzas.FindAsync(id);
        if (pizza != null)
        {
            _db.Pizzas.Remove(pizza);
            await _db.SaveChangesAsync();
        }
    }

    public async Task<Pizza?> GetByIdAsync(Guid id) => await _db.Pizzas.FirstOrDefaultAsync(p => p.PizzaId == id);   
}