using Bankomat.Core.Domain.BankAccounts.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bankomat.Persistence.BankomatDb.EntityTypesConfigurations;

public class BankAccountEntityTypeConfiguration : IEntityTypeConfiguration<BankAccount>
{
    public void Configure(EntityTypeBuilder<BankAccount> builder)
    {
        builder.ToTable("BankAccounts");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.OwnerName)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(b => b.OwnerName)
            .IsUnique();

        builder.Property(b => b.HashedPin)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(b => b.Role)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(b => b.Balance)
            .IsRequired()
            .HasColumnType("numeric(18,2)");

        builder.HasMany(b => b.Transactions)
            .WithOne(t => t.BankAccount)
            .HasForeignKey(t => t.BankAccountId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}