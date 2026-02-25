namespace BudgEAT_API.Models;

public class Wallet : BaseEntity
{
    public string Name { get; set; }
    public decimal Balance { get; set; }
}