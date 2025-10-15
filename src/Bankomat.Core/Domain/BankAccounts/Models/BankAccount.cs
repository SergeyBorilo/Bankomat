using Bankomat.Core.Common;
using Bankomat.Core.Domain.Transactions.Models;

namespace Bankomat.Core.Domain.BankAccounts.Models;

public class BankAccount : Entity
{
    public Guid Id { get; set; }
    public string? OwnerName { get; set; } = null;
    public string? HashedPin { get; set; } = null;
    public string Role { get; set; } = "User";
    public decimal Balance { get; set; }
    public List<Transaction> Transactions { get; set; } = new();
}