using Bankomat.Core.Domain.BankAccounts.Models;

namespace Bankomat.Core.Domain.BankAccounts.Common;

public interface IBankAccountRepository
{
    Task AddAsync(BankAccount account, CancellationToken cancellationToken);
    Task<BankAccount> GetByIdAsync(Guid Id, CancellationToken cancellationToken);
    void Delete(BankAccount bankAccount);
}