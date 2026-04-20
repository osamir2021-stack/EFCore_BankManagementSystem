using BankManagementSystem.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankManagementSystem.Domain.BankSystemContext;

public class BankSystemContext : DbContext
{
    private readonly string _connectionString = "Server=DESKTOP-6H54ULF\\SQLSERVER_2025; Database=BankManagementSystem; Trusted_Connection=True; TrustServerCertificate=True;";
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(_connectionString)
            .EnableSensitiveDataLogging();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BankSystemContext).Assembly);
    }
    public DbSet<Branch> Branches =>  Set<Branch>();
    public DbSet<Manager>  Managers =>  Set<Manager>();
    public DbSet<Transaction> Transactions =>  Set<Transaction>();
    public DbSet<Account> Accounts =>  Set<Account>();
    public DbSet<Customer> Customers =>  Set<Customer>();
    public DbSet<CustomerAccounts> CustomerAccounts =>  Set<CustomerAccounts>();
}