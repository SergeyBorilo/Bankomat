using MediatR;

namespace Bankomat.Application.Domain.BankAccounts.Queries;

public record GetBankAccountByIdQuery(Guid AccountId) : IRequest<BankAccountDto>;