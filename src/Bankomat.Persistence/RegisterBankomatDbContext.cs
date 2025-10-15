using Bankomat.Persistence.BankomatDb;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Bankomat.Persistence
{
    public static class RegisterBankomatDbContext
    {
        private const string ConnectionStringName = "BankomatDb";

        public static void AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString(ConnectionStringName)
                                   ?? throw new AggregateException($"Connection string: '{ConnectionStringName}' is not found in configurations.");

            services.AddDbContext<BankomatDbContext>(options =>
            {
                options.UseNpgsql(
                    connectionString,
                    npgsqlOptions =>
                    {
                        npgsqlOptions.MigrationsHistoryTable(
                            BankomatDbContext.BankomatMigrationHistory,
                            BankomatDbContext.BankomatDbSchema);
                    });
            });
        }
    }
}
