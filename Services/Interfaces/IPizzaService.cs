using Laboratory_7.Models;
namespace Laboratory_7_.Services;

public interface IPizzaService
{
    Task<List<Pizza>> GetAllAsync();
    Task<Pizza> CreateAsync(Pizza pizza);
    Task<Pizza> UpdateAsync(Pizza pizza);
    Task DeleteAsync(Guid id);
    Task<Pizza?> GetByIdAsync(Guid id);
}