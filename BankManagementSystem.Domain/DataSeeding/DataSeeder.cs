using BankManagementSystem.Infrastructure.Entities;
using BankManagementSystem.Infrastructure.Enums;
using Bogus;
using Microsoft.EntityFrameworkCore;

namespace BankManagementSystem.Domain.DataSeeding;

public class DataSeeder
{
    private readonly DbContext _context;

    public DataSeeder(DbContext context)
    {
        _context = context;
    }

    public async Task SeedAllAsync(int branchesCount = 5, int customersCount = 50, int accountsPerCustomer = 2)
    {
        await SeedBranchesAndManagersAsync(branchesCount);
        await SeedCustomersAsync(customersCount);
        await SeedAccountsAsync(customersCount * accountsPerCustomer);
        await SeedTransactionsAsync(200);
    }

    public async Task SeedBranchesAndManagersAsync(int count = 5)
    {
        if (await _context.Set<Branch>().AnyAsync()) return;

        var branchFaker = new Faker<Branch>()
            .RuleFor(b => b.Id, f => Guid.NewGuid())
            .RuleFor(b => b.Name, f => $"{f.Company.CompanyName()} Branch")
            .RuleFor(b => b.Address, f => f.Address.FullAddress())
            .RuleFor(b => b.PhoneNumber, f => f.Phone.PhoneNumber());

        var managerFaker = new Faker<Manager>()
            .RuleFor(m => m.Id, f => Guid.NewGuid())
            .RuleFor(m => m.FullName, f => f.Name.FullName())
            .RuleFor(m => m.Email, (f, m) => f.Internet.Email(m.FullName))
            .RuleFor(m => m.PhoneNumber, f => f.Phone.PhoneNumber())
            .RuleFor(m => m.HireDate, f => f.Date.Past(5));

        var branches = branchFaker.Generate(count);
        var managers = managerFaker.Generate(count);

        for (int i = 0; i < count; i++)
        {
            managers[i].BranchId = branches[i].Id;
            branches[i].Manager = managers[i];
        }

        await _context.Set<Branch>().AddRangeAsync(branches);
        await _context.Set<Manager>().AddRangeAsync(managers);
        await _context.SaveChangesAsync();
    }

    public async Task SeedCustomersAsync(int count = 50)
    {
        if (await _context.Set<Customer>().AnyAsync()) return;

        var customerFaker = new Faker<Customer>()
            .RuleFor(c => c.CustomerId, f => Guid.NewGuid())
            .RuleFor(c => c.FullName, f => f.Name.FullName())
            .RuleFor(c => c.Email, (f, c) => f.Internet.Email(c.FullName))
            .RuleFor(c => c.Phone, f => f.Phone.PhoneNumber())
            .RuleFor(c => c.Address, f => f.Address.FullAddress())
            .RuleFor(c => c.BirthDate, f => f.Date.Past(50, DateTime.Now.AddYears(-18)))
            .RuleFor(c => c.Gender, f => f.PickRandom<Gender>())
            .RuleFor(c => c.NationalIdentificationNumber, f => f.Random.Replace("#############"));

        var customers = customerFaker.Generate(count);
        await _context.Set<Customer>().AddRangeAsync(customers);
        await _context.SaveChangesAsync();
    }

    public async Task SeedAccountsAsync(int count = 100)
    {
        if (await _context.Set<Account>().AnyAsync()) return;

        var customers = await _context.Set<Customer>().ToListAsync();
        var branches = await _context.Set<Branch>().ToListAsync();

        var accountFaker = new Faker<Account>()
            .RuleFor(a => a.AccountNumber, f => Guid.NewGuid())
            .RuleFor(a => a.Balance, f => f.Random.Decimal(100, 100000))
            .RuleFor(a => a.AccountType, f => f.PickRandom<AccountType>())
            .RuleFor(a => a.OpenDate, f => f.Date.Past(3))
            .RuleFor(a => a.BranchId, f => f.PickRandom(branches).Id);

        var accounts = accountFaker.Generate(count);
        await _context.Set<Account>().AddRangeAsync(accounts);
        await _context.SaveChangesAsync();

        // Create CustomerAccounts relationships
        var customerAccountsList = new List<CustomerAccounts>();
        var random = new Random();
        
        foreach (var account in accounts)
        {
            var customer = customers[random.Next(customers.Count)];
            var customerAccount = new CustomerAccounts
            {
                CustomerAccountId = Guid.NewGuid(),
                CustomerId = customer.CustomerId,
                AccountNumber = account.AccountNumber,
                OwnerShipStartDate = account.OpenDate,
                AccountStatus = AccountStatus.Active,
                OwnerShipType = OwnerShipType.Holder
            };
            customerAccountsList.Add(customerAccount);
        }

        await _context.Set<CustomerAccounts>().AddRangeAsync(customerAccountsList);
        await _context.SaveChangesAsync();
    }

    public async Task SeedTransactionsAsync(int count = 200)
    {
        if (await _context.Set<Transaction>().AnyAsync()) return;

        var accounts = await _context.Set<Account>().ToListAsync();

        var transactionFaker = new Faker<Transaction>()
            .RuleFor(t => t.TransactionId, f => Guid.NewGuid())
            .RuleFor(t => t.TransactionDate, f => f.Date.Recent(90))
            .RuleFor(t => t.Amount, f => f.Random.Decimal(10, 5000))
            .RuleFor(t => t.TransactionType, f => f.PickRandom<TransactionType>())
            .RuleFor(t => t.Note, f => f.Lorem.Sentence())
            .RuleFor(t => t.AccountId, f => f.PickRandom(accounts).AccountNumber);

        var transactions = transactionFaker.Generate(count);
        await _context.Set<Transaction>().AddRangeAsync(transactions);
        await _context.SaveChangesAsync();
    }
}