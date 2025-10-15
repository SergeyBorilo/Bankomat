using Bankomat.Core.Common;
using Bankomat.Core.Domain.BankAccounts.Models;

namespace Bankomat.Core.Domain.Transactions.Models;

public class Transaction : Entity
{
    public Guid Id { get; set; }
    public Guid BankAccountId { get; set; }
    public string? Type { get; set; } = null;
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }

    public BankAccount? BankAccount { get; set; } = null;
}