using Laboratory_7.Models;
namespace Laboratory_7_.Services;

public interface ICustomerService
{
    Task<List<Customer>> GetAllAsync();
    Task<Customer> CreateAsync(Customer customer);
    Task<Customer> UpdateAsync(Customer customer);
    Task DeleteAsync(Guid id);
    Task<Customer?> GetByIdAsync(Guid id);
}