using Bankomat.Core.Domain.Transactions.Models;

namespace Bankomat.Core.Domain.Transactions.Common;

public interface ITransactionRepository
{
    Task<List<Transaction>> GetByAccountIdAsync(Guid bankAccountId, CancellationToken cancellationToken = default);
    Task<Transaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(Transaction transaction, CancellationToken cancellationToken);
}