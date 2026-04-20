using BankManagementSystem.Domain.Interceptors;
using BankManagementSystem.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankManagementSystem.Domain.BankSystemContext;

public class BankSystemContext : DbContext
{
    private readonly string _connectionString = "Server=DESKTOP-6H54ULF\\SQLSERVER_2025; Database=BankManagementSystem; Trusted_Connection=True; TrustServerCertificate=True;";
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(_connectionString)
            .EnableSensitiveDataLogging()
            .AddInterceptors(new AuditInterceptor());
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BankSystemContext).Assembly);

        // Apply global query filters for soft delete
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(BankSystemContext)
                    .GetMethod(nameof(SetSoftDeleteFilter), System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)
                    ?.MakeGenericMethod(entityType.ClrType);
                
                method?.Invoke(null, new object[] { modelBuilder });
            }
        }
    }

    private static void SetSoftDeleteFilter<TEntity>(ModelBuilder builder) where TEntity : BaseEntity
    {
        builder.Entity<TEntity>().HasQueryFilter(e => !e.IsDeleted);
    }

    public DbSet<Branch> Branches =>  Set<Branch>();
    public DbSet<Manager>  Managers =>  Set<Manager>();
    public DbSet<Transaction> Transactions =>  Set<Transaction>();
    public DbSet<Account> Accounts =>  Set<Account>();
    public DbSet<Customer> Customers =>  Set<Customer>();
    public DbSet<CustomerAccounts> CustomerAccounts =>  Set<CustomerAccounts>();
}