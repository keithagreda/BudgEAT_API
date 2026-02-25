using BudgEAT_API.Data;
using BudgEAT_API.Models;
using Microsoft.EntityFrameworkCore;

namespace BudgEAT_API.Services;

public class TransferService(AppDbContext context)
{
    public async Task<List<Transfer>> GetAllAsync(Ulid userId)
    {
        return await context.Transfers
            .Include(t => t.FromWalletFK)
            .Include(t => t.ToWalletFK)
            .Where(t => t.CreatorUserId == userId)
            .OrderByDescending(t => t.TransferredAt)
            .ToListAsync();
    }

    public async Task<Transfer?> GetByIdAsync(Ulid id, Ulid userId)
    {
        return await context.Transfers
            .Include(t => t.FromWalletFK)
            .Include(t => t.ToWalletFK)
            .FirstOrDefaultAsync(t => t.Id == id && t.CreatorUserId == userId);
    }

    public async Task<Transfer> CreateAsync(Transfer transfer)
    {
        var fromWallet = await context.Wallets
            .FirstOrDefaultAsync(w => w.Id == transfer.FromWalletId && w.CreatorUserId == transfer.CreatorUserId);
        var toWallet = await context.Wallets
            .FirstOrDefaultAsync(w => w.Id == transfer.ToWalletId && w.CreatorUserId == transfer.CreatorUserId);

        if (fromWallet is null || toWallet is null) throw new Exception("Wallet not found.");
        if (fromWallet.Balance < transfer.Amount) throw new Exception("Insufficient balance.");

        fromWallet.Balance -= transfer.Amount;
        toWallet.Balance += transfer.Amount;

        context.Transfers.Add(transfer);
        await context.SaveChangesAsync();
        return transfer;
    }

    public async Task<bool> DeleteAsync(Ulid id, Ulid userId)
    {
        var transfer = await GetByIdAsync(id, userId);
        if (transfer is null) return false;

        var fromWallet = await context.Wallets
            .FirstOrDefaultAsync(w => w.Id == transfer.FromWalletId && w.CreatorUserId == userId);
        var toWallet = await context.Wallets
            .FirstOrDefaultAsync(w => w.Id == transfer.ToWalletId && w.CreatorUserId == userId);

        if (fromWallet is null || toWallet is null) return false;

        // Reverse the transfer
        fromWallet.Balance += transfer.Amount;
        toWallet.Balance -= transfer.Amount;

        context.Transfers.Remove(transfer);
        await context.SaveChangesAsync();
        return true;
    }
}