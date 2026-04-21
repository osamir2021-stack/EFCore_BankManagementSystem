using BankManagementSystem.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankManagementSystem.Domain.FluentAPIConfigrations;

public class TransactionConfigration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions", schema: "Bank");
        builder.HasKey(t => t.TransactionId);
        
        builder.Property(t => t.Amount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();
        
        builder.Property(t => t.TransactionDate)
            .HasColumnType("datetime")
            .HasDefaultValueSql("GETDATE()");
        
        builder.Property(t => t.TransactionType)
            .HasConversion<string>()
            .HasMaxLength(50)
            .HasDefaultValueSql("'Deposit'")
            .IsRequired();
    }
}