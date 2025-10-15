using MediatR;

namespace Bankomat.Application.Domain.BankAccounts.Commands.Withdraw;

public record WithdrawCommand(Guid AccountId, decimal Amount) : IRequest;