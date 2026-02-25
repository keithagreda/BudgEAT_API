using BudgEAT_API.Data;
using BudgEAT_API.Models;
using Microsoft.EntityFrameworkCore;

namespace BudgEAT_API.Services;

public class RecurringTransactionService(AppDbContext context)
{
    public async Task<List<RecurringTransaction>> GetAllAsync(Ulid userId)
    {
        return await context.RecurringTransactions
            .Include(r => r.WalletFK)
            .Include(r => r.CategoryFK)
            .Where(r => r.CreatorUserId == userId)
            .ToListAsync();
    }

    public async Task<RecurringTransaction?> GetByIdAsync(Ulid id, Ulid userId)
    {
        return await context.RecurringTransactions
            .Include(r => r.WalletFK)
            .Include(r => r.CategoryFK)
            .FirstOrDefaultAsync(r => r.Id == id && r.CreatorUserId == userId);
    }

    public async Task<RecurringTransaction> CreateAsync(RecurringTransaction recurring)
    {
        context.RecurringTransactions.Add(recurring);
        await context.SaveChangesAsync();
        return recurring;
    }

    public async Task<RecurringTransaction?> UpdateAsync(Ulid id, Ulid userId, RecurringTransaction updated)
    {
        var recurring = await GetByIdAsync(id, userId);
        if (recurring is null) return null;

        recurring.Amount = updated.Amount;
        recurring.Type = updated.Type;
        recurring.CategoryId = updated.CategoryId;
        recurring.WalletId = updated.WalletId;
        recurring.Frequency = updated.Frequency;
        recurring.NextOccurenceAt = updated.NextOccurenceAt;

        await context.SaveChangesAsync();
        return recurring;
    }

    public async Task<bool> DeleteAsync(Ulid id, Ulid userId)
    {
        var recurring = await GetByIdAsync(id, userId);
        if (recurring is null) return false;

        context.RecurringTransactions.Remove(recurring);
        await context.SaveChangesAsync();
        return true;
    }

    // Called by a background job to process due recurring transactions
    public async Task ProcessDueAsync()
    {
        var now = DateTimeOffset.UtcNow;

        var due = await context.RecurringTransactions
            .Include(r => r.WalletFK)
            .Where(r => r.NextOccurenceAt <= now)
            .ToListAsync();

        foreach (var recurring in due)
        {
            var transaction = new Transaction
            {
                CreatorUserId = recurring.CreatorUserId,
                WalletId = recurring.WalletId,
                CategoryId = recurring.CategoryId,
                Amount = recurring.Amount,
                Type = recurring.Type,
                Note = $"Recurring: {recurring.CategoryFK?.Name}",
                TransactedAt = now
            };

            recurring.WalletFK!.Balance += recurring.Type == TransactionType.Income
                ? recurring.Amount
                : -recurring.Amount;

            // Advance to next occurrence
            recurring.NextOccurenceAt = recurring.Frequency switch
            {
                RecurringFrequency.Daily => now.AddDays(1),
                RecurringFrequency.Weekly => now.AddDays(7),
                RecurringFrequency.BiWeekly => now.AddDays(14),
                RecurringFrequency.Monthly => now.AddMonths(1),
                RecurringFrequency.Yearly => now.AddYears(1),
                _ => throw new Exception("Unknown frequency.")
            };

            context.Transactions.Add(transaction);
        }

        await context.SaveChangesAsync();
    }
}