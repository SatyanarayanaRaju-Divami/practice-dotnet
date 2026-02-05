using Microsoft.AspNetCore.Mvc;
using WebApplication1.Customer.Services;
using WebApplication1.Customer.DTOs;
using WebApplication1.Customer.Models;
using System.Threading.Tasks;
using System.Linq;

namespace WebApplication1.Customer.Controllers;

[ApiController]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _service;

    public CustomersController(ICustomerService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody]CreateCustomerDto dto)
    {
        var customer = await _service.CreateAsync(dto);

        return Ok(new CustomerDto
        {
            Id = customer.Id,
            Name = customer.Name
        });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Edit([FromRoute]int id, [FromBody]CreateCustomerDto dto)
    {
        var customer = await _service.EditAsync(id, dto);
        return Ok(new CustomerDto
        {
            Id = customer.Id,
            Name = customer.Name
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute]int id)
    {
        var customer = await _service.GetByIdAsync(id);
        if (customer == null) return NotFound();

        return Ok(new CustomerDto
        {
            Id = customer.Id,
            Name = customer.Name
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var customers = await _service.GetAllAsync();

        return Ok(customers.Select(c => new CustomerDto
        {
            Id = c.Id,
            Name = c.Name,
        }));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute]int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound();

        return Ok(new { message = "user deleted" });
    }
}
