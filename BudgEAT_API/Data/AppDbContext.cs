using BudgEAT_API.Converters;
using BudgEAT_API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BudgEAT_API.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) 
    : IdentityDbContext<AppUser, IdentityRole<Ulid>, Ulid>(options)
{
    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Transfer> Transfers => Set<Transfer>();
    public DbSet<Budget> Budgets => Set<Budget>();
    public DbSet<RecurringTransaction> RecurringTransactions => Set<RecurringTransaction>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // required for Identity tables

        // Wallet
        builder.Entity<Wallet>(e =>
        {
            e.HasKey(w => w.Id);
            e.Property(w => w.Balance).HasPrecision(18, 2);
            e.Property(w => w.Name).IsRequired().HasMaxLength(100);
        });

        // Category
        builder.Entity<Category>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.Name).IsRequired().HasMaxLength(100);
            e.Property(c => c.Icon).HasMaxLength(50);
        });

        // Transaction
        builder.Entity<Transaction>(e =>
        {
            e.HasKey(t => t.Id);
            e.Property(t => t.Amount).HasPrecision(18, 2);
            e.Property(t => t.Note).HasMaxLength(255);
            e.Property(t => t.Type).HasConversion<string>();

            e.HasOne(t => t.WalletFK)
                .WithMany()
                .HasForeignKey(t => t.WalletId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(t => t.CategoryFK)
                .WithMany()
                .HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Transfer
        builder.Entity<Transfer>(e =>
        {
            e.HasKey(t => t.Id);
            e.Property(t => t.Amount).HasPrecision(18, 2);
            e.Property(t => t.Note).HasMaxLength(255);

            e.HasOne(t => t.FromWalletFK)
                .WithMany()
                .HasForeignKey(t => t.FromWalletId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(t => t.ToWalletFK)
                .WithMany()
                .HasForeignKey(t => t.ToWalletId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Budget
        builder.Entity<Budget>(e =>
        {
            e.HasKey(b => b.Id);
            e.Property(b => b.LimitAmount).HasPrecision(18, 2);
            e.Property(b => b.Period).HasConversion<string>();

            e.HasOne(b => b.CategoryFK)
                .WithMany()
                .HasForeignKey(b => b.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // RecurringTransaction
        builder.Entity<RecurringTransaction>(e =>
        {
            e.HasKey(r => r.Id);
            e.Property(r => r.Amount).HasPrecision(18, 2);
            e.Property(r => r.Type).HasConversion<string>();
            e.Property(r => r.Frequency).HasConversion<string>();

            e.HasOne(r => r.WalletFK)
                .WithMany()
                .HasForeignKey(r => r.WalletId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(r => r.CategoryFK)
                .WithMany()
                .HasForeignKey(r => r.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    public override Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        var entries = ChangeTracker.Entries<BaseEntity>();

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
                entry.Entity.CreationTime = DateTimeOffset.UtcNow;

            if (entry.State == EntityState.Modified)
                entry.Entity.LastModificationTime = DateTimeOffset.UtcNow;
        }

        return base.SaveChangesAsync(ct);
    }
    
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder
            .Properties<Ulid>()
            .HaveConversion<UlidToStringConverter>()
            .HaveColumnType("varchar(26)");
    }
}