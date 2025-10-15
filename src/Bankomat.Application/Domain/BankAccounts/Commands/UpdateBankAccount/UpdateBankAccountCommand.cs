using MediatR;

namespace Bankomat.Application.Domain.BankAccounts.Commands.UpdateBankAccount;

public record UpdateBankAccountCommand(Guid Id, string OwnerName, string Role) : IRequest;