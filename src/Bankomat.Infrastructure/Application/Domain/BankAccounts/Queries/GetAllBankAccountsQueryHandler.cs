using Bankomat.Application.Domain.BankAccounts.Queries;
using Bankomat.Persistence.BankomatDb;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Security.Principal;

namespace Bankomat.Infrastructure.Application.Domain.BankAccounts.Queries;

public class GetAllBankAccountsQueryHandler(BankomatDbContext bankomatDbContext) : IRequestHandler<GetAllBankAccountsQuery, List<BankAccountDto>>
{
    public async Task<List<BankAccountDto>> Handle(GetAllBankAccountsQuery request, CancellationToken cancellationToken)
    {
        var accounts = await bankomatDbContext.BankAccounts.ToListAsync(cancellationToken);
        return new List<BankAccountDto>((IEnumerable<BankAccountDto>)accounts);
    }
}