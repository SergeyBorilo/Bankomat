namespace Bankomat.Api.Domain.BankAccounts.Requests;

public record DepositRequest(Guid AccountId, decimal Amount);