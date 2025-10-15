using MediatR;

namespace Bankomat.Application.Domain.Transactions.Queries.GetTransactions;

public record GetTransactionsByAccountQuery(Guid BankAccountId) : IRequest<List<TransactionDto>>;