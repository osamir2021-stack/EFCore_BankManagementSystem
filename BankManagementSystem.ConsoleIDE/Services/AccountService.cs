using BankManagementSystem.Domain.BankSystemContext;
using BankManagementSystem.Infrastructure.Entities;
using BankManagementSystem.Infrastructure.Enums;
using Microsoft.EntityFrameworkCore;

namespace BankManagementSystem.ConsoleIDE.Services;

public class AccountService
{
    private readonly BankSystemContext _context;

    public AccountService(BankSystemContext context)
    {
        _context = context;
    }

    public async Task ViewAllAccountsAsync()
    {
        ConsoleHelper.PrintHeader("ALL ACCOUNTS");

        var accounts = await _context.Accounts
            .AsNoTracking()
            .AsSplitQuery()
            .Include(a => a.Branch)
            .Include(a => a.CustomerAccounts)
            .ThenInclude(ca => ca.Customer)
            .ToListAsync();

        if (!accounts.Any())
        {
            Console.WriteLine("No accounts found.");
        }
        else
        {
            Console.WriteLine($"{"Account Number",-20} {"Type",-12} {"Balance",-15} {"Branch",-20} {"Owner"}");
            Console.WriteLine(new string('-', 100));

            foreach (var account in accounts)
            {
                var owner = account.CustomerAccounts?.FirstOrDefault()?.Customer?.FullName ?? "N/A";
                var shortAccNum = ConsoleHelper.Truncate(account.AccountNumber.ToString(), 8);
                Console.WriteLine($"{shortAccNum,-12} {account.AccountType,-12} ${account.Balance,-14:N2} {account.Branch?.Name ?? "N/A",-20} {owner}");
            }
        }

        ConsoleHelper.WaitForKey();
    }

    public async Task SearchAccountAsync()
    {
        ConsoleHelper.PrintHeader("SEARCH ACCOUNT");
        var searchTerm = ConsoleHelper.ReadInput("Enter Account Number (full or partial): ")?.ToLower() ?? "";

        var accounts = await _context.Accounts
            .AsNoTracking()
            .AsSplitQuery()
            .Include(a => a.Branch)
            .Include(a => a.CustomerAccounts)
            .ThenInclude(ca => ca.Customer)
            .Where(a => a.AccountNumber.ToString().ToLower().Contains(searchTerm))
            .ToListAsync();

        if (!accounts.Any())
        {
            Console.WriteLine("No accounts found matching your search.");
        }
        else
        {
            Console.WriteLine($"\nFound {accounts.Count} account(s):\n");
            foreach (var account in accounts)
            {
                DisplayAccountDetails(account);
                Console.WriteLine();
            }
        }

        ConsoleHelper.WaitForKey();
    }

    public async Task AddAccountAsync()
    {
        ConsoleHelper.PrintHeader("ADD NEW ACCOUNT");

        try
        {
            var customerId = ConsoleHelper.ReadGuid("Customer ID (owner): ");
            if (customerId == null) throw new Exception("Invalid Customer ID!");

            var customer = await _context.Customers.FindAsync(customerId);
            if (customer == null) throw new Exception("Customer not found!");

            var branches = await _context.Branches.ToListAsync();
            Console.WriteLine("\nAvailable Branches:");
            foreach (var branch in branches)
            {
                Console.WriteLine($"  {branch.Id}: {branch.Name}");
            }

            var branchId = ConsoleHelper.ReadGuid("\nBranch ID: ");
            if (branchId == null) throw new Exception("Invalid Branch ID!");

            Console.WriteLine("\nAccount Types:");
            Console.WriteLine("  1. Deposit");
            Console.WriteLine("  2. Saving");
            Console.WriteLine("  3. Transfer");
            var typeInput = ConsoleHelper.ReadInput("Select Account Type (1-3): ");
            var accountType = typeInput switch
            {
                "2" => AccountType.Saving,
                "3" => AccountType.Transfer,
                _ => AccountType.Deposit
            };

            var balance = ConsoleHelper.ReadDecimal("Initial Balance: ");
            if (balance == null) throw new Exception("Invalid balance amount!");

            var accountNumber = Guid.NewGuid();
            var account = new Account
            {
                AccountNumber = accountNumber,
                Balance = balance.Value,
                AccountType = accountType,
                OpenDate = DateTime.Now,
                BranchId = branchId.Value
            };

            var customerAccount = new CustomerAccounts
            {
                CustomerAccountId = Guid.NewGuid(),
                CustomerId = customerId.Value,
                AccountNumber = accountNumber,
                OwnerShipStartDate = DateTime.UtcNow,
                AccountStatus = AccountStatus.Active,
                OwnerShipType = OwnerShipType.Holder
            };

            await _context.Accounts.AddAsync(account);
            await _context.CustomerAccounts.AddAsync(customerAccount);
            await _context.SaveChangesAsync();

            ConsoleHelper.ShowSuccess($"Account created successfully! Account Number: {accountNumber}");
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError(ex.Message);
        }

        ConsoleHelper.WaitForKey();
    }

    public async Task UpdateAccountAsync()
    {
        ConsoleHelper.PrintHeader("UPDATE ACCOUNT");
        var accountNumber = ConsoleHelper.ReadGuid("Enter Account Number: ");

        if (accountNumber == null)
        {
            ConsoleHelper.ShowError("Invalid Account Number format!");
            ConsoleHelper.WaitForKey();
            return;
        }

        var account = await _context.Accounts.FindAsync(accountNumber);
        if (account == null)
        {
            ConsoleHelper.ShowError("Account not found!");
            ConsoleHelper.WaitForKey();
            return;
        }

        Console.WriteLine($"\nEditing account: {account.AccountNumber}\n");
        Console.WriteLine("(Press Enter to keep current value)\n");

        Console.WriteLine("Account Types: 1=Deposit, 2=Saving, 3=Transfer");
        var typeInput = ConsoleHelper.ReadInput($"Account Type [{(int)account.AccountType}]: ");
        if (!string.IsNullOrWhiteSpace(typeInput))
        {
            account.AccountType = typeInput switch
            {
                "2" => AccountType.Saving,
                "3" => AccountType.Transfer,
                _ => AccountType.Deposit
            };
        }

        try
        {
            await _context.SaveChangesAsync();
            ConsoleHelper.ShowSuccess("Account updated successfully!");
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Error updating account: {ex.Message}");
        }

        ConsoleHelper.WaitForKey();
    }

    public async Task DeleteAccountAsync()
    {
        ConsoleHelper.PrintHeader("DELETE ACCOUNT");
        var accountNumber = ConsoleHelper.ReadGuid("Enter Account Number: ");

        if (accountNumber == null)
        {
            ConsoleHelper.ShowError("Invalid Account Number format!");
            ConsoleHelper.WaitForKey();
            return;
        }

        var account = await _context.Accounts
            .Include(a => a.CustomerAccounts)
            .Include(a => a.Transactions)
            .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);

        if (account == null)
        {
            ConsoleHelper.ShowError("Account not found!");
            ConsoleHelper.WaitForKey();
            return;
        }

        Console.WriteLine($"\nAccount to delete: {account.AccountNumber}");
        Console.WriteLine($"Current Balance: ${account.Balance:N2}");
        if (account.Transactions?.Any() == true)
        {
            ConsoleHelper.ShowWarning($"This account has {account.Transactions.Count} transaction(s)!");
        }

        if (ConsoleHelper.Confirm("Are you sure you want to delete?"))
        {
            try
            {
                _context.Accounts.Remove(account);
                await _context.SaveChangesAsync();
                ConsoleHelper.ShowSuccess("Account deleted successfully!");
            }
            catch (Exception ex)
            {
                ConsoleHelper.ShowError($"Error deleting account: {ex.Message}");
            }
        }
        else
        {
            Console.WriteLine("Delete cancelled.");
        }

        ConsoleHelper.WaitForKey();
    }

    public async Task DepositMoneyAsync()
    {
        ConsoleHelper.PrintHeader("DEPOSIT MONEY");
        var accountNumber = ConsoleHelper.ReadGuid("Enter Account Number: ");

        if (accountNumber == null)
        {
            ConsoleHelper.ShowError("Invalid Account Number format!");
            ConsoleHelper.WaitForKey();
            return;
        }

        var account = await _context.Accounts.FindAsync(accountNumber);
        if (account == null)
        {
            ConsoleHelper.ShowError("Account not found!");
            ConsoleHelper.WaitForKey();
            return;
        }

        if (account.IsDeleted)
        {
            ConsoleHelper.ShowError("Account Is Deleted/Suspended");
            ConsoleHelper.WaitForKey();
            return;
        }
        Console.WriteLine($"\nCurrent Balance: ${account.Balance:N2}");
        var amount = ConsoleHelper.ReadDecimal("Enter Deposit Amount: ");

        if (amount == null || amount <= 0)
        {
            ConsoleHelper.ShowError("Invalid amount!");
            ConsoleHelper.WaitForKey();
            return;
        }

        try
        {
            account.Balance += amount.Value;

            var transaction = new Transaction
            {
                TransactionId = Guid.NewGuid(),
                AccountId = accountNumber.Value,
                Amount = amount.Value,
                TransactionType = TransactionType.Deposit,
                TransactionDate = DateTime.Now,
                Note = "Cash deposit"
            };

            await _context.Transactions.AddAsync(transaction);
            await _context.SaveChangesAsync();

            ConsoleHelper.ShowSuccess($"Successfully deposited ${amount.Value:N2}");
            Console.WriteLine($"New Balance: ${account.Balance:N2}");
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Error processing deposit: {ex.Message}");
        }

        ConsoleHelper.WaitForKey();
    }

    public async Task WithdrawMoneyAsync()
    {
        ConsoleHelper.PrintHeader("WITHDRAW MONEY");
        var accountNumber = ConsoleHelper.ReadGuid("Enter Account Number: ");

        if (accountNumber == null)
        {
            ConsoleHelper.ShowError("Invalid Account Number format!");
            ConsoleHelper.WaitForKey();
            return;
        }

        var account = await _context.Accounts.FindAsync(accountNumber);
        if (account == null)
        {
            ConsoleHelper.ShowError("Account not found!");
            ConsoleHelper.WaitForKey();
            return;
        }

        Console.WriteLine($"\nCurrent Balance: ${account.Balance:N2}");
        var amount = ConsoleHelper.ReadDecimal("Enter Withdrawal Amount: ");

        if (amount == null || amount <= 0)
        {
            ConsoleHelper.ShowError("Invalid amount!");
            ConsoleHelper.WaitForKey();
            return;
        }

        if (amount > account.Balance)
        {
            ConsoleHelper.ShowError("Insufficient funds!");
            ConsoleHelper.WaitForKey();
            return;
        }

        try
        {
            account.Balance -= amount.Value;

            var transaction = new Transaction
            {
                TransactionId = Guid.NewGuid(),
                AccountId = accountNumber.Value,
                Amount = amount.Value,
                TransactionType = TransactionType.Withdrawal,
                TransactionDate = DateTime.Now,
                Note = "Cash withdrawal"
            };

            await _context.Transactions.AddAsync(transaction);
            await _context.SaveChangesAsync();

            ConsoleHelper.ShowSuccess($"Successfully withdrew ${amount.Value:N2}");
            Console.WriteLine($"New Balance: ${account.Balance:N2}");
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Error processing withdrawal: {ex.Message}");
        }

        ConsoleHelper.WaitForKey();
    }

    public async Task ViewAccountBalanceAsync()
    {
        ConsoleHelper.PrintHeader("ACCOUNT BALANCE");
        var accountNumber = ConsoleHelper.ReadGuid("Enter Account Number: ");

        if (accountNumber == null)
        {
            ConsoleHelper.ShowError("Invalid Account Number format!");
            ConsoleHelper.WaitForKey();
            return;
        }

        var account = await _context.Accounts
            .Include(a => a.Branch)
            .Include(a => a.CustomerAccounts)
            .ThenInclude(ca => ca.Customer)
            .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);

        if (account == null)
        {
            ConsoleHelper.ShowError("Account not found!");
            ConsoleHelper.WaitForKey();
            return;
        }

        DisplayAccountDetails(account, detailed: true);
        ConsoleHelper.WaitForKey();
    }

    private static void DisplayAccountDetails(Account account, bool detailed = false)
    {
        Console.WriteLine($"Account Number:      {account.AccountNumber}");
        Console.WriteLine($"Account Type:        {account.AccountType}");
        Console.WriteLine($"Current Balance:     ${account.Balance:N2}");
        Console.WriteLine($"Open Date:           {account.OpenDate:yyyy-MM-dd}");
        Console.WriteLine($"Branch:              {account.Branch?.Name ?? "N/A"}");

        if (detailed)
        {
            Console.WriteLine($"Created At:          {account.CreatedAt}");
            Console.WriteLine($"Created By:          {account.CreatedBy}");
            if (account.UpdatedAt.HasValue)
            {
                Console.WriteLine($"Updated At:          {account.UpdatedAt}");
                Console.WriteLine($"Updated By:          {account.UpdatedBy}");
            }
        }
    }
}