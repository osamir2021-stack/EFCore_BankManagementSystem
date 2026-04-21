using BankManagementSystem.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankManagementSystem.Domain.FluentAPIConfigrations;

public class CustomerAccountConfigration 
    : IEntityTypeConfiguration<CustomerAccounts>
{
    public void Configure(EntityTypeBuilder<CustomerAccounts> builder)
    {
        builder.ToTable("CustomerAccounts", schema: "Bank");
        
        builder.HasKey(ca => new {ca.CustomerAccountId, ca.CustomerId})
            .HasName("PK_CustomerAccounts");
        
        builder.HasOne(ca => ca.Account)
            .WithMany(account => account.CustomerAccounts)
            .HasForeignKey(ca => ca.AccountNumber)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(ca => ca.Customer)
            .WithMany(customer => customer.CustomerAccounts)
            .HasForeignKey(ca => ca.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.Property(ca => ca.OwnerShipType)
            .HasConversion<string>()
            .HasMaxLength(50)
            .HasColumnName("OwnerShipType");

        builder.Property(ca => ca.OwnerShipStartDate)
            .HasColumnType("datetime")
            .HasDefaultValueSql("GETDATE()");

        builder.Property(ac => ac.AccountStatus)
            .HasConversion<string>()
            .HasMaxLength(50)
            .HasColumnName("AccountStatus");
    }
}