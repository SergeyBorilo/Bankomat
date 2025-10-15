using MediatR;

namespace Bankomat.Application.Domain.BankAccounts.Commands.Deposit;

public record DepositCommand(Guid AccountId, decimal Amount) : IRequest;