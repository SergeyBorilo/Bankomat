using Bankomat.Core.Domain.Transactions.Common;
using Bankomat.Core.Domain.Transactions.Models;
using Bankomat.Persistence.BankomatDb;
using Microsoft.EntityFrameworkCore;

namespace Bankomat.Infrastructure.Core.Domain.Transactions.Common;

public class TransactionRepository(BankomatDbContext bankomatDbContext) : ITransactionRepository
{
    public async Task<List<Transaction>> GetByAccountIdAsync(Guid bankAccountId, CancellationToken cancellationToken = default)
    {
        return await bankomatDbContext.Transactions
            .Where(t => t.BankAccountId == bankAccountId)
            .OrderByDescending(t => t.Date).ToListAsync(cancellationToken);
    }

    public async Task<Transaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await bankomatDbContext.Transactions.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task AddAsync(Transaction transaction, CancellationToken cancellationToken)
    {
        await bankomatDbContext.Transactions.AddAsync(transaction, cancellationToken);
    }
}