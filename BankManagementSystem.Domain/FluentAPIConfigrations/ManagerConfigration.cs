using BankManagementSystem.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankManagementSystem.Domain.FluentAPIConfigrations;

public class ManagerConfigration : IEntityTypeConfiguration<Manager>
{
    public void Configure(EntityTypeBuilder<Manager> builder)
    {
        builder.ToTable("Managers", schema: "Bank");
        
        builder.HasKey(manager => manager.Id)
            .HasName("PK_Manager");
        
        builder.Property(manager => manager.PhoneNumber)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(manager => manager.Email)
            .IsRequired()
            .HasMaxLength(150);
        
        builder.Property(manager => manager.FullName)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(manager => manager.HireDate)
            .HasColumnType("datetime")
            .IsRequired()
            .HasDefaultValueSql("GETDATE()");
    }
}