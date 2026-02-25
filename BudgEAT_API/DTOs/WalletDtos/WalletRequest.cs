// DTOs/WalletRequest.cs
namespace BudgEAT_API.DTOs.WalletDtos;

public class WalletRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal InitialBalance { get; set; }
}

public class CategoryRequest
{
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
}

public class TransactionRequest
{
    public Ulid WalletId { get; set; }
    public Ulid CategoryId { get; set; }
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    public string Note { get; set; } = string.Empty;
    public DateTimeOffset? TransactedAt { get; set; }
}

public class TransferRequest
{
    public Ulid FromWalletId { get; set; }
    public Ulid ToWalletId { get; set; }
    public decimal Amount { get; set; }
    public string Note { get; set; } = string.Empty;
    public DateTimeOffset? TransferredAt { get; set; }
}

public class BudgetRequest
{
    public Ulid CategoryId { get; set; }
    public decimal LimitAmount { get; set; }
    public BudgetPeriod Period { get; set; }
    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset EndsAt { get; set; }
}

public class RecurringTransactionRequest
{
    public Ulid WalletId { get; set; }
    public Ulid CategoryId { get; set; }
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    public RecurringFrequency Frequency { get; set; }
    public DateTimeOffset NextOccurrenceAt { get; set; }
}