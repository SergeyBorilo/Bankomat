using MediatR;

namespace Bankomat.Application.Domain.BankAccounts.Queries;

public record GetAllBankAccountsQuery() : IRequest<List<BankAccountDto>>;