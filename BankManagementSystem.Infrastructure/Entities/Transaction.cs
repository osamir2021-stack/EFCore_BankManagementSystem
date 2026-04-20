using BankManagementSystem.Infrastructure.Enums;

namespace BankManagementSystem.Infrastructure.Entities;

public class Transaction : BaseEntity
{
    public Guid TransactionId { get; set; } = Guid.NewGuid();
    public DateTime TransactionDate { get; set; } = DateTime.Now;
    public decimal Amount { get; set; }
    public TransactionType TransactionType { get; set; }
    public string? Note { get; set; }
    
    public Guid AccountId { get; set; }
    public Account? Account { get; set; }
}