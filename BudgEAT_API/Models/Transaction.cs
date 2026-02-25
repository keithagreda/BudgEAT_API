namespace BudgEAT_API.Models;

public class Transaction : BaseEntity
{
    public Ulid WalletId { get; set; }
    public Wallet WalletFK { get; set; }
    public Ulid CategoryId { get; set; }
    public Category CategoryFK { get; set; }
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    public string Note { get; set; }
    public DateTimeOffset TransactedAt { get; set; }
}