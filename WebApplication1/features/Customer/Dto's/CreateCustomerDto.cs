namespace WebApplication1.Customer.DTOs;

//payload for creating a new customer

public class CreateCustomerDto
{
    public string Name { get; set; }

    public string Email { get; set; }
}