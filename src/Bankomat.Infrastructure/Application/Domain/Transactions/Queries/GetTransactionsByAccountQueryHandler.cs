using Bankomat.Application.Domain.Transactions.Queries.GetTransactions;
using Bankomat.Core.Domain.Transactions.Common;
using MediatR;

namespace Bankomat.Infrastructure.Application.Domain.Transactions.Queries;

public class GetTransactionsByAccountQueryHandler(
    ITransactionRepository transactionRepository) : IRequestHandler<GetTransactionsByAccountQuery, List<TransactionDto>>
{
    public async Task<List<TransactionDto>> Handle(GetTransactionsByAccountQuery request, CancellationToken cancellationToken)
    {
        var transactions = await transactionRepository.GetByAccountIdAsync(request.BankAccountId, cancellationToken);
        return transactions.Select(t => new TransactionDto (t.Id, t.BankAccountId, t.Type, t.Amount, t.Date)).ToList();
    }
}