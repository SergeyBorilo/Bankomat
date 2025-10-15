using MediatR;

namespace Bankomat.Application.Domain.BankAccounts.Queries;

public record GetBalanceQuery(Guid AccountId) : IRequest<decimal>;