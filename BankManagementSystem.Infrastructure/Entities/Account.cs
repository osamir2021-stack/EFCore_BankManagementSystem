namespace BankManagementSystem.Infrastructure.Entities;

public class Account
{
    public Guid AccountNumber { get; set; } 
    public decimal Balance { get; set; }
    public AccountType AccountType { get; set; }
    public DateTime OpenDate { get; set; } =  DateTime.Now;
    
    public Guid BranchId { get; set; }
    public Branch Branch { get; set; }
    
    public ICollection<Transaction> Transactions { get; set; } = [];
}

public enum AccountType
{
    Deposit = 1,
    Withdrawal,
    Transfer,
    Saving
}