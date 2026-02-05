using CustomerModel = WebApplication1.Customer.Models.Customer;
using WebApplication1.Customer.DTOs;

namespace WebApplication1.Customer.Services;

public interface ICustomerService
{
    Task<CustomerModel> CreateAsync(CreateCustomerDto dto);
    Task<CustomerModel> EditAsync(int id, CreateCustomerDto dto);
    Task<CustomerModel?> GetByIdAsync(int id);
    Task<List<CustomerModel>> GetAllAsync();
    Task<bool> DeleteAsync(int id);
}