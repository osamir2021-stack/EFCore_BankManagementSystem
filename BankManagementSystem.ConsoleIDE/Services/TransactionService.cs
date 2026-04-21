using BankManagementSystem.Domain.BankSystemContext;
using BankManagementSystem.Infrastructure.Entities;
using BankManagementSystem.Infrastructure.Enums;
using Microsoft.EntityFrameworkCore;

namespace BankManagementSystem.ConsoleIDE.Services;

public class TransactionService
{
    private readonly BankSystemContext _context;

    public TransactionService(BankSystemContext context)
    {
        _context = context;
    }

    public async Task ViewAllTransactionsAsync()
    {
        ConsoleHelper.PrintHeader("ALL TRANSACTIONS");

        var transactions = await _context.Transactions
            .AsNoTracking()
            .Include(t => t.Account)
            .OrderByDescending(t => t.TransactionDate)
            .Take(50)
            .ToListAsync();

        if (!transactions.Any())
        {
            Console.WriteLine("No transactions found.");
        }
        else
        {
            Console.WriteLine($"{"Date",-20} {"Type",-15} {"Amount",-12} {"Account",-20} {"Note"}");
            Console.WriteLine(new string('-', 100));

            foreach (var t in transactions)
            {
                var shortAccNum = ConsoleHelper.Truncate(t.Account?.AccountNumber.ToString() ?? "N/A", 8);
                var sign = t.TransactionType == TransactionType.Deposit ? "+" : "-";
                Console.WriteLine($"{t.TransactionDate:yyyy-MM-dd HH:mm} {t.TransactionType,-15} {sign}${t.Amount,-10:N2} {shortAccNum,-20} {t.Note ?? "N/A"}");
            }
        }

        ConsoleHelper.WaitForKey();
    }

    public async Task SearchTransactionAsync()
    {
        ConsoleHelper.PrintHeader("SEARCH TRANSACTION");
        var transactionId = ConsoleHelper.ReadGuid("Enter Transaction ID: ");

        if (transactionId == null)
        {
            ConsoleHelper.ShowError("Invalid Transaction ID format!");
            ConsoleHelper.WaitForKey();
            return;
        }

        var transaction = await _context.Transactions
            .Include(t => t.Account)
            .FirstOrDefaultAsync(t => t.TransactionId == transactionId);

        if (transaction == null)
        {
            Console.WriteLine("Transaction not found.");
        }
        else
        {
            Console.WriteLine($"Transaction ID: {transaction.TransactionId}");
            Console.WriteLine($"Date: {transaction.TransactionDate}");
            Console.WriteLine($"Type: {transaction.TransactionType}");
            Console.WriteLine($"Amount: ${transaction.Amount:N2}");
            Console.WriteLine($"Account: {transaction.Account?.AccountNumber}");
            Console.WriteLine($"Note: {transaction.Note ?? "N/A"}");
        }

        ConsoleHelper.WaitForKey();
    }

    public async Task AddTransactionAsync()
    {
        ConsoleHelper.PrintHeader("ADD NEW TRANSACTION");

        try
        {
            var accountNumber = ConsoleHelper.ReadGuid("Account Number: ");
            if (accountNumber == null) throw new Exception("Invalid Account Number!");

            var account = await _context.Accounts.FindAsync(accountNumber);
            if (account == null) throw new Exception("Account not found!");

            Console.WriteLine("\nTransaction Types:");
            Console.WriteLine("  1. Deposit");
            Console.WriteLine("  2. Withdrawal");
            Console.WriteLine("  3. Transfer");
            var typeInput = ConsoleHelper.ReadInput("Select Type (1-3): ");
            var transactionType = typeInput switch
            {
                "2" => TransactionType.Withdrawal,
                "3" => TransactionType.Transfer,
                _ => TransactionType.Deposit
            };

            var amount = ConsoleHelper.ReadDecimal("Amount: ");
            if (amount == null || amount <= 0) throw new Exception("Invalid amount!");

            if (transactionType == TransactionType.Withdrawal && amount > account.Balance)
                throw new Exception("Insufficient funds!");

            var note = ConsoleHelper.ReadInput("Note (optional): ");

            if (transactionType == TransactionType.Deposit)
                account.Balance += amount.Value;
            else
                account.Balance -= amount.Value;

            var transaction = new Transaction
            {
                TransactionId = Guid.NewGuid(),
                AccountId = accountNumber.Value,
                TransactionType = transactionType,
                Amount = amount.Value,
                TransactionDate = DateTime.Now,
                Note = note
            };

            await _context.Transactions.AddAsync(transaction);
            await _context.SaveChangesAsync();

            ConsoleHelper.ShowSuccess("Transaction added successfully!");
            Console.WriteLine($"New Account Balance: ${account.Balance:N2}");
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Error adding transaction: {ex.Message}");
        }

        ConsoleHelper.WaitForKey();
    }

    public async Task ViewCustomerTransactionsAsync()
    {
        ConsoleHelper.PrintHeader("CUSTOMER TRANSACTIONS");
        var customerId = ConsoleHelper.ReadGuid("Enter Customer ID: ");

        if (customerId == null)
        {
            ConsoleHelper.ShowError("Invalid Customer ID format!");
            ConsoleHelper.WaitForKey();
            return;
        }

        var customer = await _context.Customers
            .AsNoTracking()
            .AsSplitQuery()
            .Include(c => c.CustomerAccounts)
            .ThenInclude(ca => ca.Account)
            .ThenInclude(a => a!.Transactions)
            .FirstOrDefaultAsync(c => c.CustomerId == customerId);

        if (customer == null)
        {
            ConsoleHelper.ShowError("Customer not found!");
            ConsoleHelper.WaitForKey();
            return;
        }

        Console.WriteLine($"\nTransactions for: {customer.FullName}\n");

        var transactions = customer.CustomerAccounts?
            .SelectMany(ca => ca.Account?.Transactions ?? new List<Transaction>())
            .OrderByDescending(t => t.TransactionDate)
            .ToList();

        if (transactions?.Any() != true)
        {
            Console.WriteLine("No transactions found for this customer.");
        }
        else
        {
            foreach (var t in transactions)
            {
                var sign = t.TransactionType == TransactionType.Deposit ? "+" : "-";
                Console.WriteLine($"  {t.TransactionDate:yyyy-MM-dd} | {t.TransactionType,-12} | {sign}${t.Amount:N2} | {t.Note ?? "N/A"}");
            }
        }

        ConsoleHelper.WaitForKey();
    }

    public async Task ViewAccountTransactionsAsync()
    {
        ConsoleHelper.PrintHeader("ACCOUNT TRANSACTIONS");
        var accountNumber = ConsoleHelper.ReadGuid("Enter Account Number: ");

        if (accountNumber == null)
        {
            ConsoleHelper.ShowError("Invalid Account Number format!");
            ConsoleHelper.WaitForKey();
            return;
        }

        var account = await _context.Accounts
            .AsNoTracking()
            .Include(a => a.Transactions)
            .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);

        if (account == null)
        {
            ConsoleHelper.ShowError("Account not found!");
            ConsoleHelper.WaitForKey();
            return;
        }

        Console.WriteLine($"\nTransactions for Account: {account.AccountNumber}\n");

        if (!account.Transactions?.Any() == true)
        {
            Console.WriteLine("No transactions found for this account.");
        }
        else
        {
            foreach (var t in account.Transactions.OrderByDescending(t => t.TransactionDate))
            {
                var sign = t.TransactionType == TransactionType.Deposit ? "+" : "-";
                Console.WriteLine($"  {t.TransactionDate:yyyy-MM-dd HH:mm} | {t.TransactionType,-12} | {sign}${t.Amount:N2} | {t.Note ?? "N/A"}");
            }
        }

        ConsoleHelper.WaitForKey();
    }
}