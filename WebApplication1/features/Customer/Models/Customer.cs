namespace WebApplication1.Customer.Models;

public class Customer
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Email { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Customer() { } // EF Core

    public Customer(string name, string email)
    {
        Name = name;
        Email = email;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(string name, string email)
    {
        Name = name;
        Email = email;
    }
}