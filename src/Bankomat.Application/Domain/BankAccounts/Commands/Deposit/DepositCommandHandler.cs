using Bankomat.Core.Common;
using Bankomat.Core.Domain.BankAccounts.Common;
using Bankomat.Core.Domain.Transactions.Models;
using MediatR;

namespace Bankomat.Application.Domain.BankAccounts.Commands.Deposit;

public class DepositCommandHandler(
    IBankAccountRepository bankAccountRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<DepositCommand>
{
    public async Task Handle(DepositCommand request, CancellationToken cancellationToken)
    {
        var account = await bankAccountRepository.GetByIdAsync(request.AccountId, cancellationToken);

        if (account is null)
        {
            throw new KeyNotFoundException("Bank account not found");
        }

        account.Balance += request.Amount;

        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            BankAccountId = account.Id,
            Amount = request.Amount,
            Type = "Deposit",
            Date = DateTime.UtcNow
        };

        account.Transactions.Add(transaction);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}