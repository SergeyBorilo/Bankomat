using Bankomat.Core.Common;
using Bankomat.Core.Domain.BankAccounts.Common;
using MediatR;

namespace Bankomat.Application.Domain.BankAccounts.Commands.DeleteBankAccount;

public class DeleteBankAccountHandler(
    IBankAccountRepository bankAccountRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteBankAccountCommand>
{
    public async Task Handle(DeleteBankAccountCommand command, CancellationToken cancellationToken)
    {
        var bankAccount = await bankAccountRepository.GetByIdAsync(command.Id, cancellationToken);
        if (bankAccount is null)
        {
            throw new KeyNotFoundException($"Bank account with ID '{command.Id}' not found.");
        }

        bankAccountRepository.Delete(bankAccount);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}