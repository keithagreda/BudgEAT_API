namespace BudgEAT_API.Models;

public class Transfer : BaseEntity
{
    public Ulid FromWalletId { get; set; }
    public Wallet FromWalletFK { get; set; }
    public Ulid ToWalletId { get; set; }
    public Wallet ToWalletFK { get; set; }
    public decimal Amount { get; set; }
    public string Note { get; set; }
    public DateTimeOffset TransferredAt { get; set; }
}