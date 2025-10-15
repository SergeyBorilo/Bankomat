using Bankomat.Core.Domain.BankAccounts.Models;
using Bankomat.Core.Domain.Transactions.Models;
using Bankomat.Persistence.BankomatDb.EntityTypesConfigurations;
using Microsoft.EntityFrameworkCore;

namespace Bankomat.Persistence.BankomatDb;

public class BankomatDbContext(DbContextOptions<BankomatDbContext> options) : DbContext(options)
{
    public const string BankomatDbSchema = "bankomat";

    public const string BankomatMigrationHistory = "__BankomatMigrationHistory";

    public DbSet<BankAccount> BankAccounts { get; set; }
    
    public DbSet<Transaction> Transactions { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // todo: do it only for local development
        optionsBuilder.LogTo(Console.WriteLine);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(BankomatDbSchema);
        modelBuilder.ApplyConfiguration(new BankAccountEntityTypeConfiguration());
        modelBuilder.ApplyConfiguration(new TransactionEntityTypeConfiguration());
    }
}