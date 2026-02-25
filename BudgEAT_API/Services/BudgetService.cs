using BudgEAT_API.Data;
using BudgEAT_API.Models;
using Microsoft.EntityFrameworkCore;

namespace BudgEAT_API.Services;

public class BudgetService(AppDbContext context)
{
    public async Task<List<Budget>> GetAllAsync(Ulid userId)
    {
        return await context.Budgets
            .Include(b => b.CategoryFK)
            .Where(b => b.CreatorUserId == userId)
            .ToListAsync();
    }

    public async Task<Budget?> GetByIdAsync(Ulid id, Ulid userId)
    {
        return await context.Budgets
            .Include(b => b.CategoryFK)
            .FirstOrDefaultAsync(b => b.Id == id && b.CreatorUserId == userId);
    }

    public async Task<Budget> CreateAsync(Budget budget)
    {
        context.Budgets.Add(budget);
        await context.SaveChangesAsync();
        return budget;
    }

    public async Task<Budget?> UpdateAsync(Ulid id, Ulid userId, Budget updated)
    {
        var budget = await GetByIdAsync(id, userId);
        if (budget is null) return null;

        budget.CategoryId = updated.CategoryId;
        budget.LimitAmount = updated.LimitAmount;
        budget.Period = updated.Period;
        budget.StartsAt = updated.StartsAt;
        budget.EndsAt = updated.EndsAt;

        await context.SaveChangesAsync();
        return budget;
    }

    public async Task<bool> DeleteAsync(Ulid id, Ulid userId)
    {
        var budget = await GetByIdAsync(id, userId);
        if (budget is null) return false;

        context.Budgets.Remove(budget);
        await context.SaveChangesAsync();
        return true;
    }

    // Check if a transaction exceeds the budget for its category
    public async Task<bool> IsOverBudgetAsync(Ulid userId, Ulid categoryId, decimal amount)
    {
        var now = DateTimeOffset.UtcNow;

        var budget = await context.Budgets
            .FirstOrDefaultAsync(b => b.CreatorUserId == userId
                && b.CategoryId == categoryId
                && b.StartsAt <= now
                && b.EndsAt >= now);

        if (budget is null) return false;

        var totalSpent = await context.Transactions
            .Where(t => t.CreatorUserId == userId
                && t.CategoryId == categoryId
                && t.Type == TransactionType.Expense
                && t.TransactedAt >= budget.StartsAt
                && t.TransactedAt <= budget.EndsAt)
            .SumAsync(t => t.Amount);

        return (totalSpent + amount) > budget.LimitAmount;
    }
}