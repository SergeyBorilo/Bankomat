using MediatR;

namespace Bankomat.Application.Domain.Transactions.Queries.GetTransactions;

public record TransactionDto(Guid Id, Guid BankAccountId, string? Type, decimal Amount, DateTime Date);