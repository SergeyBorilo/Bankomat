using Bankomat.Application.Domain.BankAccounts.Queries;
using Bankomat.Persistence.BankomatDb;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Bankomat.Infrastructure.Application.Domain.BankAccounts.Queries;

public class GetBankAccountByIdQueryHandler(BankomatDbContext bankomatDbContext)
    : IRequestHandler<GetBankAccountByIdQuery, BankAccountDto>
{
    public async Task<BankAccountDto> Handle(GetBankAccountByIdQuery request, CancellationToken cancellationToken)
    {
        var account = await bankomatDbContext.BankAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.AccountId, cancellationToken);

        if (account is null)
        {
            throw new KeyNotFoundException($"Bank account with ID '{request.AccountId}' not found.");
        }

        return new BankAccountDto(account.Id, account.OwnerName, account.Role, account.Balance);
    }
}