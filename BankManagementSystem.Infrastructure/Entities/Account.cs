using BankManagementSystem.Infrastructure.Enums;

namespace BankManagementSystem.Infrastructure.Entities;

public class Account : BaseEntity
{
    public Guid AccountNumber { get; set; } = Guid.NewGuid();
    public decimal Balance { get; set; }
    public AccountType AccountType { get; set; }
    public DateTime OpenDate { get; set; } = DateTime.Now;
    
    public Guid BranchId { get; set; }
    public Branch? Branch { get; set; }
    
    public ICollection<Transaction> Transactions { get; set; } = [];
    public ICollection<CustomerAccounts> CustomerAccounts { get; set; } = [];
}