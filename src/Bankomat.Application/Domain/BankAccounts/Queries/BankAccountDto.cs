using MediatR;

namespace Bankomat.Application.Domain.BankAccounts.Queries;

public record BankAccountDto(Guid Id, string OwnerName, string Role, decimal Balance) : IRequest;