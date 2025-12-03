using Laboratory_7.Models;
using Laboratory_7.Data;
using Microsoft.EntityFrameworkCore;
namespace Laboratory_7_.Services;

public class CustomerService : ICustomerService
{
    private readonly DbPizzeria _db;

    public CustomerService(DbPizzeria db) => _db = db;
    
    public async Task<List<Customer>> GetAllAsync()
    {
        var customers = await _db.Customers.Where(c => !(c.Name == "Anonymous" && c.Surname == "Customer")).ToListAsync();

        foreach (var c in customers)
        {
            if (string.IsNullOrWhiteSpace(c.Name) && string.IsNullOrWhiteSpace(c.Surname))
            {
                c.Name = null;
                c.Surname = null;
            }
        }

        return customers;
    }

    public async Task<Customer> CreateAsync(Customer customer)
    {
        customer.CustomerId = Guid.NewGuid();
        _db.Customers.Add(customer);
        await _db.SaveChangesAsync();
        return customer;
    }

    public async Task<Customer> UpdateAsync(Customer customer)
    {
        _db.Customers.Update(customer);
        await _db.SaveChangesAsync();
        return customer;
    }

    public async Task DeleteAsync(Guid id)
    {
        var customer = await _db.Customers.FindAsync(id);
        if (customer != null)
        {
            _db.Customers.Remove(customer);
            await _db.SaveChangesAsync();
        }
    }

    public async Task<Customer?> GetByIdAsync(Guid id) => await _db.Customers.FirstOrDefaultAsync(c => c.CustomerId == id);
}