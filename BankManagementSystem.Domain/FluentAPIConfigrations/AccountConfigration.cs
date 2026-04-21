using System.Globalization;
using BankManagementSystem.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankManagementSystem.Domain.FluentAPIConfigrations;

public class AccountConfigration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts", schema: "Bank");
        
        builder.HasKey(account => account.AccountNumber);
        
        builder.Property(account => account.Balance)
            .HasColumnType("decimal(18,2)")
            .HasDefaultValueSql("0.00");

        builder.Property(account => account.AccountType)
            .HasConversion<string>()
            .HasColumnType("nvarchar")
            .HasMaxLength(20)
            .HasDefaultValueSql("'Savings'");
        
        builder.Property(account => account.OpenDate)
            .HasColumnType("datetime")
            .HasDefaultValueSql("GETDATE()");

        builder.HasMany(account => account.Transactions)
            .WithOne(transaction => transaction.Account)
            .HasForeignKey(transaction => transaction.AccountId)
            .OnDelete(DeleteBehavior.Cascade);
        
    }
}