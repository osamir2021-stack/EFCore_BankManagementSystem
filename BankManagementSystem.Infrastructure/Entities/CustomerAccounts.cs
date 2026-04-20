using BankManagementSystem.Infrastructure.Enums;

namespace BankManagementSystem.Infrastructure.Entities;

public class CustomerAccounts : BaseEntity
{
    public Guid CustomerAccountId { get; set; } = Guid.NewGuid();
    public Guid CustomerId { get; set; }
    public Guid AccountNumber { get; set; }
    public DateTime OwnerShipStartDate { get; set; } = DateTime.UtcNow;
    public AccountStatus AccountStatus { get; set; }
    public OwnerShipType OwnerShipType { get; set; }
    
    public Account? Account { get; set; }
    public Customer? Customer { get; set; }
}