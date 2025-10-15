using MediatR;

namespace Bankomat.Application.Domain.BankAccounts.Commands.CreateBankAccount;

public record CreateBankAccountCommand(string OwnerName, string Pin, string Role) : IRequest<Guid>;