using BankManagementSystem.Domain.BankSystemContext;
using BankManagementSystem.Infrastructure.Entities;
using BankManagementSystem.Infrastructure.Enums;
using Microsoft.EntityFrameworkCore;

namespace BankManagementSystem.ConsoleIDE.Services;

public class ReportService
{
    private readonly BankSystemContext _context;

    public ReportService(BankSystemContext context)
    {
        _context = context;
    }

    public async Task ShowTotalDepositsVsWithdrawalsAsync()
    {
        ConsoleHelper.PrintHeader("TOTAL DEPOSITS VS WITHDRAWALS");

        var deposits = await _context.Transactions
            .Where(t => t.TransactionType == TransactionType.Deposit)
            .SumAsync(t => t.Amount);

        var withdrawals = await _context.Transactions
            .Where(t => t.TransactionType == TransactionType.Withdrawal)
            .SumAsync(t => t.Amount);

        var transfers = await _context.Transactions
            .Where(t => t.TransactionType == TransactionType.Transfer)
            .SumAsync(t => t.Amount);

        Console.WriteLine($"Total Deposits:    ${deposits:N2}");
        Console.WriteLine($"Total Withdrawals: ${withdrawals:N2}");
        Console.WriteLine($"Total Transfers:   ${transfers:N2}");
        Console.WriteLine($"Net Flow:          ${deposits - withdrawals:N2}");

        ConsoleHelper.WaitForKey();
    }

    public async Task ShowTopCustomersByBalanceAsync()
    {
        ConsoleHelper.PrintHeader("TOP 10 CUSTOMERS BY BALANCE");

        var customers = await _context.Customers
            .Include(c => c.CustomerAccounts)
            .ThenInclude(ca => ca.Account)
            .ToListAsync();

        var topCustomers = customers
            .Select(c => new
            {
                Customer = c,
                TotalBalance = c.CustomerAccounts?.Sum(ca => ca.Account?.Balance ?? 0) ?? 0
            })
            .OrderByDescending(x => x.TotalBalance)
            .Take(10)
            .ToList();

        Console.WriteLine($"{"Rank",-6} {"Name",-25} {"Total Balance"}");
        Console.WriteLine(new string('-', 50));

        for (int i = 0; i < topCustomers.Count; i++)
        {
            Console.WriteLine($"{i + 1,-6} {topCustomers[i].Customer.FullName,-25} ${topCustomers[i].TotalBalance:N2}");
        }

        ConsoleHelper.WaitForKey();
    }

    public async Task ShowBranchSummaryAsync()
    {
        ConsoleHelper.PrintHeader("BRANCH SUMMARY REPORT");

        var branches = await _context.Branches
            .AsNoTracking()
            .Include(b => b.Accounts)
            .Include(b => b.Manager)
            .ToListAsync();

        foreach (var branch in branches)
        {
            var totalBalance = branch.Accounts?.Sum(a => a.Balance) ?? 0;
            var accountCount = branch.Accounts?.Count ?? 0;

            Console.WriteLine($"Branch: {branch.Name}");
            Console.WriteLine($"  Manager: {branch.Manager?.FullName ?? "N/A"}");
            Console.WriteLine($"  Total Accounts: {accountCount}");
            Console.WriteLine($"  Total Balance: ${totalBalance:N2}");
            Console.WriteLine();
        }

        var grandTotal = branches.Sum(b => b.Accounts?.Sum(a => a.Balance) ?? 0);
        Console.WriteLine($"GRAND TOTAL: ${grandTotal:N2}");

        ConsoleHelper.WaitForKey();
    }

    public async Task ShowTransactionsByDateRangeAsync()
    {
        ConsoleHelper.PrintHeader("TRANSACTIONS BY DATE RANGE");

        var startDate = ConsoleHelper.ReadDate("Start Date (yyyy-MM-dd): ");
        var endDate = ConsoleHelper.ReadDate("End Date (yyyy-MM-dd): ");

        if (startDate == null || endDate == null)
        {
            ConsoleHelper.ShowError("Invalid date format!");
            ConsoleHelper.WaitForKey();
            return;
        }

        var transactions = await _context.Transactions
            .Include(t => t.Account)
            .Where(t => t.TransactionDate >= startDate && t.TransactionDate <= endDate.Value.AddDays(1))
            .OrderByDescending(t => t.TransactionDate)
            .ToListAsync();

        Console.WriteLine($"\nTransactions from {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}:\n");

        if (!transactions.Any())
        {
            Console.WriteLine("No transactions found in this date range.");
        }
        else
        {
            var totalDeposits = transactions
                .Where(t => t.TransactionType == TransactionType.Deposit)
                .Sum(t => t.Amount);
            var totalWithdrawals = transactions
                .Where(t => t.TransactionType == TransactionType.Withdrawal)
                .Sum(t => t.Amount);

            Console.WriteLine($"Total Deposits:    ${totalDeposits:N2}");
            Console.WriteLine($"Total Withdrawals: ${totalWithdrawals:N2}");
            Console.WriteLine($"\nFound {transactions.Count} transaction(s):\n");

            foreach (var t in transactions)
            {
                var sign = t.TransactionType == TransactionType.Deposit ? "+" : "-";
                Console.WriteLine($"  {t.TransactionDate:yyyy-MM-dd HH:mm} | {t.TransactionType,-12} | {sign}${t.Amount:N2}");
            }
        }

        ConsoleHelper.WaitForKey();
    }
}