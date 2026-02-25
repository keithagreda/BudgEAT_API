namespace BudgEAT_API.Models;

public class Budget : BaseEntity
{
    public Ulid CategoryId { get; set; }
    public Category CategoryFK { get; set; }
    public decimal LimitAmount { get; set; }
    public BudgetPeriod Period { get; set; }
    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset EndsAt { get; set; }
}