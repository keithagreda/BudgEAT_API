using System.Security.Claims;
using BudgEAT_API.DTOs.WalletDtos;
using BudgEAT_API.Extensions;
using BudgEAT_API.Models;
using BudgEAT_API.Services;

namespace BudgEAT_API.Endpoints;

// Endpoints/TransactionEndpoints.cs

public static class TransactionEndpoints
{
    public static void MapTransactionEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/transactions").RequireAuthorization();

        group.MapGet("/", async (TransactionService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var transactions = await service.GetAllAsync(userId);
            return Results.Ok(transactions);
        });

        group.MapGet("/{id}", async (Ulid id, TransactionService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var transaction = await service.GetByIdAsync(id, userId);
            return transaction is null ? Results.NotFound() : Results.Ok(transaction);
        });

        group.MapPost("/", async (TransactionRequest request, TransactionService service, BudgetService budgetService, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();

            var isOverBudget = await budgetService.IsOverBudgetAsync(userId, request.CategoryId, request.Amount);

            var transaction = new Transaction
            {
                Id = Ulid.NewUlid(),
                CreatorUserId = userId,
                WalletId = request.WalletId,
                CategoryId = request.CategoryId,
                Amount = request.Amount,
                Type = request.Type,
                Note = request.Note,
                TransactedAt = request.TransactedAt ?? DateTimeOffset.UtcNow
            };

            var created = await service.CreateAsync(transaction);

            return Results.Created($"/api/transactions/{created.Id}", new
            {
                Transaction = created,
                OverBudgetWarning = isOverBudget // warn the client but still allow it
            });
        });

        group.MapPut("/{id}", async (Ulid id, TransactionRequest request, TransactionService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var updated = new Transaction
            {
                WalletId = request.WalletId,
                CategoryId = request.CategoryId,
                Amount = request.Amount,
                Type = request.Type,
                Note = request.Note,
                TransactedAt = request.TransactedAt ?? DateTimeOffset.UtcNow
            };
            var result = await service.UpdateAsync(id, userId, updated);
            return result is null ? Results.NotFound() : Results.Ok(result);
        });

        group.MapDelete("/{id}", async (Ulid id, TransactionService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var deleted = await service.DeleteAsync(id, userId);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}