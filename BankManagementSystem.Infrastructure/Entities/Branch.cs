namespace BankManagementSystem.Infrastructure.Entities;

public class Branch : BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public Manager Manager { get; set; }
    public ICollection<Account> Accounts { get; set; } = [];
}