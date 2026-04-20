namespace BankManagementSystem.Infrastructure.Entities;

public class Customer
{
    public Guid CustomerId { get; set; } =  Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateTime? BirthDate { get; set; }
    public Gender Gender { get; set; }
    public string NationalIdentificationNumber { get; set; } = string.Empty;
}

public enum Gender
{
    Male = 1,
    Female
}