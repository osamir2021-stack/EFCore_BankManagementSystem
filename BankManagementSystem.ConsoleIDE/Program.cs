using BankManagementSystem.ConsoleIDE.Services;
using BankManagementSystem.Domain.BankSystemContext;
using BankManagementSystem.Domain.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace BankManagementSystem.ConsoleIDE;

public class Program
{
    public static async Task Main(string[] args)
    {
        using var context = new BankSystemContext();

        Console.WriteLine("Initializing database and seeding data...");
        await context.Database.MigrateAsync();
        
        var seeder = new DataSeeder(context);
        await seeder.SeedAllAsync(branchesCount: 5, customersCount: 20, accountsPerCustomer: 2);
        
        Console.WriteLine("Data seeded successfully!");
        Console.WriteLine("\nPress any key to continue to the main menu...");
        Console.ReadKey(true);

        var customerService = new CustomerService(context);
        var accountService = new AccountService(context);
        var branchService = new BranchService(context);
        var transactionService = new TransactionService(context);
        var reportService = new ReportService(context);

        await ShowMainMenuAsync(customerService, accountService, branchService, transactionService, reportService);
    }

    private static async Task ShowMainMenuAsync(
        CustomerService customerService,
        AccountService accountService,
        BranchService branchService,
        TransactionService transactionService,
        ReportService reportService)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║         BANK MANAGEMENT SYSTEM CONSOLE                   ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════╣");
            Console.WriteLine("║                                                          ║");
            Console.WriteLine("║   1. Customers Management                                ║");
            Console.WriteLine("║   2. Accounts Management                                 ║");
            Console.WriteLine("║   3. Branches Management                                 ║");
            Console.WriteLine("║   4. Transactions Management                             ║");
            Console.WriteLine("║   5. Reports                                             ║");
            Console.WriteLine("║   0. Exit                                                ║");
            Console.WriteLine("║                                                          ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
            Console.Write("\nSelect an option: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    await ShowCustomerMenuAsync(customerService);
                    break;
                case "2":
                    await ShowAccountMenuAsync(accountService);
                    break;
                case "3":
                    await ShowBranchMenuAsync(branchService);
                    break;
                case "4":
                    await ShowTransactionMenuAsync(transactionService);
                    break;
                case "5":
                    await ShowReportsMenuAsync(reportService);
                    break;
                case "0":
                    Console.WriteLine("\nGoodbye!");
                    return;
                default:
                    ConsoleHelper.ShowError("Invalid option!");
                    break;
            }
        }
    }

    private static async Task ShowCustomerMenuAsync(CustomerService service)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║              CUSTOMERS MANAGEMENT                        ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════╣");
            Console.WriteLine("║   1. View All Customers                                  ║");
            Console.WriteLine("║   2. Search Customer                                     ║");
            Console.WriteLine("║   3. Add New Customer                                    ║");
            Console.WriteLine("║   4. Update Customer                                     ║");
            Console.WriteLine("║   5. Delete Customer                                     ║");
            Console.WriteLine("║   6. View Customer Details                               ║");
            Console.WriteLine("║   0. Back                                                ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
            Console.Write("\nSelect an option: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    await service.ViewAllCustomersAsync();
                    break;
                case "2":
                    await service.SearchCustomerAsync();
                    break;
                case "3":
                    await service.AddCustomerAsync();
                    break;
                case "4":
                    await service.UpdateCustomerAsync();
                    break;
                case "5":
                    await service.DeleteCustomerAsync();
                    break;
                case "6":
                    await service.ViewCustomerDetailsAsync();
                    break;
                case "0":
                    return;
                default:
                    ConsoleHelper.ShowError("Invalid option!");
                    break;
            }
        }
    }

    private static async Task ShowAccountMenuAsync(AccountService service)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║              ACCOUNTS MANAGEMENT                         ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════╣");
            Console.WriteLine("║   1. View All Accounts                                   ║");
            Console.WriteLine("║   2. Search Account                                      ║");
            Console.WriteLine("║   3. Add New Account                                     ║");
            Console.WriteLine("║   4. Update Account                                      ║");
            Console.WriteLine("║   5. Delete Account                                      ║");
            Console.WriteLine("║   6. Deposit Money                                       ║");
            Console.WriteLine("║   7. Withdraw Money                                      ║");
            Console.WriteLine("║   8. View Account Balance                                ║");
            Console.WriteLine("║   0. Back                                                ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
            Console.Write("\nSelect an option: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    await service.ViewAllAccountsAsync();
                    break;
                case "2":
                    await service.SearchAccountAsync();
                    break;
                case "3":
                    await service.AddAccountAsync();
                    break;
                case "4":
                    await service.UpdateAccountAsync();
                    break;
                case "5":
                    await service.DeleteAccountAsync();
                    break;
                case "6":
                    await service.DepositMoneyAsync();
                    break;
                case "7":
                    await service.WithdrawMoneyAsync();
                    break;
                case "8":
                    await service.ViewAccountBalanceAsync();
                    break;
                case "0":
                    return;
                default:
                    ConsoleHelper.ShowError("Invalid option!");
                    break;
            }
        }
    }

    private static async Task ShowBranchMenuAsync(BranchService service)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║              BRANCHES MANAGEMENT                         ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════╣");
            Console.WriteLine("║   1. View All Branches                                   ║");
            Console.WriteLine("║   2. Search Branch                                       ║");
            Console.WriteLine("║   3. Add New Branch                                      ║");
            Console.WriteLine("║   4. Update Branch                                       ║");
            Console.WriteLine("║   5. Delete Branch                                       ║");
            Console.WriteLine("║   0. Back                                                ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
            Console.Write("\nSelect an option: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    await service.ViewAllBranchesAsync();
                    break;
                case "2":
                    await service.SearchBranchAsync();
                    break;
                case "3":
                    await service.AddBranchAsync();
                    break;
                case "4":
                    await service.UpdateBranchAsync();
                    break;
                case "5":
                    await service.DeleteBranchAsync();
                    break;
                case "0":
                    return;
                default:
                    ConsoleHelper.ShowError("Invalid option!");
                    break;
            }
        }
    }

    private static async Task ShowTransactionMenuAsync(TransactionService service)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║           TRANSACTIONS MANAGEMENT                        ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════╣");
            Console.WriteLine("║   1. View All Transactions                               ║");
            Console.WriteLine("║   2. Search Transaction                                  ║");
            Console.WriteLine("║   3. Add New Transaction                                 ║");
            Console.WriteLine("║   4. View Customer Transactions                          ║");
            Console.WriteLine("║   5. View Account Transactions                           ║");
            Console.WriteLine("║   0. Back                                                ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
            Console.Write("\nSelect an option: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    await service.ViewAllTransactionsAsync();
                    break;
                case "2":
                    await service.SearchTransactionAsync();
                    break;
                case "3":
                    await service.AddTransactionAsync();
                    break;
                case "4":
                    await service.ViewCustomerTransactionsAsync();
                    break;
                case "5":
                    await service.ViewAccountTransactionsAsync();
                    break;
                case "0":
                    return;
                default:
                    ConsoleHelper.ShowError("Invalid option!");
                    break;
            }
        }
    }

    private static async Task ShowReportsMenuAsync(ReportService service)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                   REPORTS                                ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════╣");
            Console.WriteLine("║   1. Total Deposits vs Withdrawals                       ║");
            Console.WriteLine("║   2. Top 10 Customers by Balance                         ║");
            Console.WriteLine("║   3. Branch Summary Report                               ║");
            Console.WriteLine("║   4. Transactions by Date Range                          ║");
            Console.WriteLine("║   0. Back                                                ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
            Console.Write("\nSelect an option: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    await service.ShowTotalDepositsVsWithdrawalsAsync();
                    break;
                case "2":
                    await service.ShowTopCustomersByBalanceAsync();
                    break;
                case "3":
                    await service.ShowBranchSummaryAsync();
                    break;
                case "4":
                    await service.ShowTransactionsByDateRangeAsync();
                    break;
                case "0":
                    return;
                default:
                    ConsoleHelper.ShowError("Invalid option!");
                    break;
            }
        }
    }
}