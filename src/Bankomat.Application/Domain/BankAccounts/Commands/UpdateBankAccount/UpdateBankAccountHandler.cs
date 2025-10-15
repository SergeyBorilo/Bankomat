using Bankomat.Core.Common;
using Bankomat.Core.Domain.BankAccounts.Common;
using MediatR;

namespace Bankomat.Application.Domain.BankAccounts.Commands.UpdateBankAccount;

public class UpdateBankAccountHandler(
    IBankAccountRepository bankAccountRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateBankAccountCommand>
{
    public async Task Handle(UpdateBankAccountCommand command, CancellationToken cancellationToken)
    {
        var bankAccount = await bankAccountRepository.GetByIdAsync(command.Id, cancellationToken);
        if (bankAccount is null)
        {
            throw new KeyNotFoundException($"Bank account with ID '{command.Id}' not found.");
        }

        bankAccount.OwnerName = command.OwnerName;
        bankAccount.Role = command.Role;

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}