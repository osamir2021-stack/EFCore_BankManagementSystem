namespace BankManagementSystem.Infrastructure.Enums;

public enum TransactionType
{
    Deposit,
    Withdrawal,
    Transfer
}
public enum AccountStatus
{
    Active = 1,
    Inactive,
    Expired,
    Closed
}
public enum OwnerShipType
{
    Holder = 1,
    CoHolder
}
public enum Gender
{
    Male = 1,
    Female
}
public enum AccountType
{
    Deposit = 1,
    Withdrawal,
    Transfer,
    Saving
}