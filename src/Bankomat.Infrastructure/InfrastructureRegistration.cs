using Bankomat.Core.Common;
using Bankomat.Core.Domain.BankAccounts.Common;
using Bankomat.Core.Domain.Transactions.Common;
using Bankomat.Infrastructure.Core.Common;
using Bankomat.Infrastructure.Core.Domain.BankAccounts.Common;
using Bankomat.Infrastructure.Exceptions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using Bankomat.Infrastructure.Core.Domain.Transactions.Common;

namespace Bankomat.Infrastructure
{
    public static class InfrastructureRegistration
    {
        public static void AddInfrastructureServices(this IServiceCollection  service, IConfiguration  configuration)
        {
            service.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            //UnitOfWork
            service.AddScoped<IUnitOfWork, UnitOfWork>();

            //Repository
            service.AddScoped<IBankAccountRepository, BankAccountRepository>();
            service.AddScoped<ITransactionRepository, TransactionRepository>();

            // exceptions
            service.AddSingleton<IExceptionToResponseMapper, ExceptionToResponseMapper>();
            service.AddSingleton<IExceptionToResponseDeveloperMapper, ExceptionToResponseDeveloperMapper>();
            service.AddTransient<ExceptionHandlerDeveloperMiddleware>();
            service.AddTransient<ExceptionHandlerMiddleware>();
        }
    }
}
