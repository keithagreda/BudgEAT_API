
// Endpoints/RecurringTransactionEndpoints.cs

using System.Security.Claims;
using BudgEAT_API.DTOs.WalletDtos;
using BudgEAT_API.Extensions;
using BudgEAT_API.Models;
using BudgEAT_API.Services;

namespace BudgEAT_API.Endpoints;

public static class RecurringTransactionEndpoints
{
    public static void MapRecurringTransactionEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/recurring-transactions").RequireAuthorization();

        group.MapGet("/", async (RecurringTransactionService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var recurring = await service.GetAllAsync(userId);
            return Results.Ok(recurring);
        });

        group.MapGet("/{id}", async (Ulid id, RecurringTransactionService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var recurring = await service.GetByIdAsync(id, userId);
            return recurring is null ? Results.NotFound() : Results.Ok(recurring);
        });

        group.MapPost("/", async (RecurringTransactionRequest request, RecurringTransactionService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var recurring = new RecurringTransaction
            {
                Id = Ulid.NewUlid(),
                CreatorUserId = userId,
                WalletId = request.WalletId,
                CategoryId = request.CategoryId,
                Amount = request.Amount,
                Type = request.Type,
                Frequency = request.Frequency,
                NextOccurenceAt = request.NextOccurrenceAt
            };
            var created = await service.CreateAsync(recurring);
            return Results.Created($"/api/recurring-transactions/{created.Id}", created);
        });

        group.MapPut("/{id}", async (Ulid id, RecurringTransactionRequest request, RecurringTransactionService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var updated = new RecurringTransaction
            {
                WalletId = request.WalletId,
                CategoryId = request.CategoryId,
                Amount = request.Amount,
                Type = request.Type,
                Frequency = request.Frequency,
                NextOccurenceAt = request.NextOccurrenceAt
            };
            var result = await service.UpdateAsync(id, userId, updated);
            return result is null ? Results.NotFound() : Results.Ok(result);
        });

        group.MapDelete("/{id}", async (Ulid id, RecurringTransactionService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var deleted = await service.DeleteAsync(id, userId);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}