using CustomerModel = WebApplication1.Customer.Models.Customer;
using WebApplication1.Customer.DTOs;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Customer.Services;

public class CustomerService : ICustomerService
{
    private readonly AppDbContext _context;

    public CustomerService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CustomerModel> CreateAsync(CreateCustomerDto dto)
    {
        var customer = new CustomerModel(dto.Name, dto.Email);

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return customer;
    }

    public async Task<CustomerModel> EditAsync(int id, CreateCustomerDto dto)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null)
        {
            throw new KeyNotFoundException("Customer not found");
        }

        customer.UpdateDetails(dto.Name, dto.Email);

        await _context.SaveChangesAsync();

        return customer;
    }

    public async Task<CustomerModel?> GetByIdAsync(int id)
    {
        return await _context.Customers
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<List<CustomerModel>> GetAllAsync()
    {
        return await _context.Customers.ToListAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null)
        {
            return false;
        }

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();

        return true;
    }
}