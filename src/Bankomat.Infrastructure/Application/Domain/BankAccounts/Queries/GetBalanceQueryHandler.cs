using Bankomat.Application.Domain.BankAccounts.Queries;
using Bankomat.Persistence.BankomatDb;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Bankomat.Infrastructure.Application.Domain.BankAccounts.Queries;

public class GetBalanceQueryHandler(BankomatDbContext bankomatDbContext) : IRequestHandler<GetBalanceQuery, decimal>
{
    public async Task<decimal> Handle(GetBalanceQuery request, CancellationToken cancellationToken)
    {
        var account = await bankomatDbContext.BankAccounts.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.AccountId, cancellationToken);
        if (account == null)
        {
            throw new KeyNotFoundException($"BankAccount with ID '{request.AccountId}' not found.");
        }

        return account.Balance;
    }
}