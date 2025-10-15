using Bankomat.Core.Domain.BankAccounts.Common;
using Bankomat.Core.Domain.BankAccounts.Models;
using Bankomat.Persistence.BankomatDb;
using Microsoft.EntityFrameworkCore;

namespace Bankomat.Infrastructure.Core.Domain.BankAccounts.Common;

public class BankAccountRepository(BankomatDbContext bankomatDbContext) : IBankAccountRepository
{
    public async Task AddAsync(BankAccount account, CancellationToken cancellationToken)
    {
        await bankomatDbContext.BankAccounts.AddAsync(account, cancellationToken);
    }

    public async Task<BankAccount> GetByIdAsync(Guid Id, CancellationToken cancellationToken)
    {
        return await bankomatDbContext.BankAccounts.FirstOrDefaultAsync(account => account.Id == Id, cancellationToken);
    }

    public void Delete(BankAccount bankAccount)
    {
        bankomatDbContext.BankAccounts.Remove(bankAccount);
    }
}