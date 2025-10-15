namespace Bankomat.Api.Domain.BankAccounts.Requests;

public record WithdrawRequest(Guid AccountId, decimal Amount);