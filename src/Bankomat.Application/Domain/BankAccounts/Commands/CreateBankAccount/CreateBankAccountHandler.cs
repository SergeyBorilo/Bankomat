using Bankomat.Core.Common;
using Bankomat.Core.Domain.BankAccounts.Common;
using Bankomat.Core.Domain.BankAccounts.Models;
using Bankomat.Core.Security;
using MediatR;

namespace Bankomat.Application.Domain.BankAccounts.Commands.CreateBankAccount;

public class CreateBankAccountHandler(
    IBankAccountRepository bankAccountRepository, 
    IUnitOfWork unitOfWork) : IRequestHandler<CreateBankAccountCommand, Guid>
{
    public async Task<Guid> Handle(CreateBankAccountCommand request, CancellationToken cancellationToken)
    {
        var hashedPin = PinHasher.Hash(request.Pin);
        var account = new BankAccount
        {
            Id = Guid.NewGuid(),
            OwnerName = request.OwnerName,
            Role = request.Role,
            HashedPin = hashedPin,
            Balance = 0
        };

        await bankAccountRepository.AddAsync(account, cancellationToken);
        
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return account.Id;
    }
}