using Bankomat.Core.Common;
using Bankomat.Persistence.BankomatDb;

namespace Bankomat.Infrastructure.Core.Common;

public class UnitOfWork(BankomatDbContext bankomatDbContext) : IUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await bankomatDbContext.SaveChangesAsync(cancellationToken);
    }
}