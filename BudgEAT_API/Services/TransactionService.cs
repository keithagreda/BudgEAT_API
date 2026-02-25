using BudgEAT_API.Data;
using BudgEAT_API.Models;
using Microsoft.EntityFrameworkCore;


namespace BudgEAT_API.Services;

public class TransactionService(AppDbContext context)
{
    public async Task<List<Transaction>> GetAllAsync(Ulid userId)
    {
        return await context.Transactions
            .Include(t => t.WalletFK)
            .Include(t => t.CategoryFK)
            .Where(t => t.CreatorUserId == userId)
            .OrderByDescending(t => t.TransactedAt)
            .ToListAsync();
    }

    public async Task<Transaction?> GetByIdAsync(Ulid id, Ulid userId)
    {
        return await context.Transactions
            .Include(t => t.WalletFK)
            .Include(t => t.CategoryFK)
            .FirstOrDefaultAsync(t => t.Id == id && t.CreatorUserId == userId);
    }

    public async Task<Transaction> CreateAsync(Transaction transaction)
    {
        var wallet = await context.Wallets
            .FirstOrDefaultAsync(w => w.Id == transaction.WalletId && w.CreatorUserId == transaction.CreatorUserId);

        if (wallet is null) throw new Exception("Wallet not found.");

        // Update wallet balance
        wallet.Balance += transaction.Type == TransactionType.Income
            ? transaction.Amount
            : -transaction.Amount;

        context.Transactions.Add(transaction);
        await context.SaveChangesAsync(); // both committed atomically
        return transaction;
    }

    public async Task<Transaction?> UpdateAsync(Ulid id, Ulid userId, Transaction updated)
    {
        var transaction = await GetByIdAsync(id, userId);
        if (transaction is null) return null;

        var wallet = await context.Wallets
            .FirstOrDefaultAsync(w => w.Id == transaction.WalletId && w.CreatorUserId == userId);

        if (wallet is null) return null;

        // Reverse the old transaction effect on balance
        wallet.Balance += transaction.Type == TransactionType.Income
            ? -transaction.Amount
            : transaction.Amount;

        // Apply the new transaction effect on balance
        wallet.Balance += updated.Type == TransactionType.Income
            ? updated.Amount
            : -updated.Amount;

        transaction.Amount = updated.Amount;
        transaction.Type = updated.Type;
        transaction.CategoryId = updated.CategoryId;
        transaction.Note = updated.Note;
        transaction.TransactedAt = updated.TransactedAt;

        await context.SaveChangesAsync();
        return transaction;
    }

    public async Task<bool> DeleteAsync(Ulid id, Ulid userId)
    {
        var transaction = await GetByIdAsync(id, userId);
        if (transaction is null) return false;

        var wallet = await context.Wallets
            .FirstOrDefaultAsync(w => w.Id == transaction.WalletId && w.CreatorUserId == userId);

        if (wallet is null) return false;

        // Reverse the balance effect
        wallet.Balance += transaction.Type == TransactionType.Income
            ? -transaction.Amount
            : transaction.Amount;

        context.Transactions.Remove(transaction);
        await context.SaveChangesAsync();
        return true;
    }
}