using BankManagementSystem.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankManagementSystem.Domain.FluentAPIConfigrations;

public class BranchConfigration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ToTable("Branches", schema: "Bank");
        builder.HasKey(x => x.Id)
            .HasName("PK_Branch");
        
        builder.HasOne(branch => branch.Manager)
            .WithOne(manager => manager.Branch)
            .HasForeignKey<Manager>(manager => manager.BranchId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.Property(branch => branch.Name)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(branch => branch.PhoneNumber)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(branch => branch.Address)
            .IsRequired()
            .HasMaxLength(50);
    }
}