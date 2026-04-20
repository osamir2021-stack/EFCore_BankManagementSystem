using BankManagementSystem.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankManagementSystem.Domain.FluentAPIConfigrations;

public class CustomerConfigration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers", schema: "Bank");
        builder.HasKey(c => c.CustomerId)
            .HasName("PK_Customer");
        builder.Property(c => c.FullName)
            .HasColumnName("FullName")
            .HasColumnType("nvarchar")
            .HasMaxLength(200)
            .IsRequired();
        
        builder.Property(c => c.Email)
            .HasColumnName("Email")
            .HasColumnType("nvarchar")
            .HasMaxLength(200);
        
        builder.Property(c => c.Phone)
            .HasColumnName("Phone")
            .HasColumnType("nvarchar")
            .HasMaxLength(50)
            .IsRequired();
        
        builder.Property(c => c.Address)
            .HasColumnName("Address")
            .HasColumnType("nvarchar")
            .HasMaxLength(200)
            .IsRequired();
        
        builder.Property(c => c.BirthDate)
            .HasColumnName("BirthDate")
            .HasColumnType("datetime");
        
        builder.Property(c => c.Gender)
            .HasConversion<string>()
            .HasColumnName("Gender")
            .HasColumnType("nvarchar")
            .HasMaxLength(10)
            .IsRequired();
        
        builder.Property(c => c.NationalIdentificationNumber)
            .HasColumnName("NationalNumber")
            .HasColumnType("nvarchar")
            .HasMaxLength(50)
            .IsRequired();
    }
}