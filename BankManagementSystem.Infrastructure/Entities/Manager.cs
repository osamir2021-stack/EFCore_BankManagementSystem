namespace BankManagementSystem.Infrastructure.Entities;

public class Manager : BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime HireDate { get; set; } = DateTime.Now;
    public Guid BranchId { get; set; }
    public Branch Branch { get; set; }
}