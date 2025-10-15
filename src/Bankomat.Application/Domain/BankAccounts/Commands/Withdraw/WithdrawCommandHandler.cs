using Bankomat.Core.Common;
using Bankomat.Core.Domain.BankAccounts.Common;
using Bankomat.Core.Domain.Transactions.Models;
using MediatR;

namespace Bankomat.Application.Domain.BankAccounts.Commands.Withdraw;

public class WithdrawCommandHandler(
    IBankAccountRepository bankAccountRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<WithdrawCommand>
{
    public async Task Handle(WithdrawCommand request, CancellationToken cancellationToken)
    {
        var account = await bankAccountRepository.GetByIdAsync(request.AccountId, cancellationToken);

        if (account is null)
            throw new KeyNotFoundException("Bank account not found");

        if (account.Balance < request.Amount)
            throw new InvalidOperationException("Insufficient balance");

        account.Balance -= request.Amount;

        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            BankAccountId = account.Id,
            Amount = request.Amount,
            Type = "Withdraw",
            Date = DateTime.UtcNow
        };

        account.Transactions.Add(transaction);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}