namespace BudgEAT_API.Models;

public class RecurringTransaction : BaseEntity
{
    public Ulid CategoryId { get; set; }
    public Category CategoryFK { get; set; }
    public Ulid WalletId { get; set; }
    public Wallet WalletFK { get; set; }
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    public RecurringFrequency Frequency { get; set; }
    public DateTimeOffset NextOccurenceAt { get; set; }
}