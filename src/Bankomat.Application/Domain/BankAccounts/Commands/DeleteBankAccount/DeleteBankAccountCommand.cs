using MediatR;

namespace Bankomat.Application.Domain.BankAccounts.Commands.DeleteBankAccount;

public record DeleteBankAccountCommand(Guid Id) : IRequest;