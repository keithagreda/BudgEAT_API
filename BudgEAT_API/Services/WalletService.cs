using BudgEAT_API.Data;
using BudgEAT_API.Models;
using Microsoft.EntityFrameworkCore;

namespace BudgEAT_API.Services;

public class WalletService(AppDbContext context)
{
    public async Task<List<Wallet>> GetAllAsync(Ulid userId)
    {
        return await context.Wallets
            .Where(w => w.CreatorUserId == userId)
            .ToListAsync();
    }

    public async Task<Wallet?> GetByIdAsync(Ulid id, Ulid userId)
    {
        return await context.Wallets
            .FirstOrDefaultAsync(w => w.Id == id && w.CreatorUserId == userId);
    }

    public async Task<Wallet> CreateAsync(Wallet wallet)
    {
        context.Wallets.Add(wallet);
        await context.SaveChangesAsync();
        return wallet;
    }

    public async Task<Wallet?> UpdateAsync(Ulid id, Ulid userId, Wallet updated)
    {
        var wallet = await GetByIdAsync(id, userId);
        if (wallet is null) return null;

        wallet.Name = updated.Name;
        
        await context.SaveChangesAsync();
        return wallet;
    }

    public async Task<bool> DeleteAsync(Ulid id, Ulid userId)
    {
        var wallet = await GetByIdAsync(id, userId);
        if (wallet is null) return false;

        context.Wallets.Remove(wallet);
        await context.SaveChangesAsync();
        return true;
    }
}