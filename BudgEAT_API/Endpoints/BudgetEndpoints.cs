using System.Security.Claims;
using BudgEAT_API.DTOs.WalletDtos;
using BudgEAT_API.Extensions;
using BudgEAT_API.Models;
using BudgEAT_API.Services;

namespace BudgEAT_API.Endpoints;

// Endpoints/BudgetEndpoints.cs

public static class BudgetEndpoints
{
    public static void MapBudgetEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/budgets").RequireAuthorization();

        group.MapGet("/", async (BudgetService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var budgets = await service.GetAllAsync(userId);
            return Results.Ok(budgets);
        });

        group.MapGet("/{id}", async (Ulid id, BudgetService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var budget = await service.GetByIdAsync(id, userId);
            return budget is null ? Results.NotFound() : Results.Ok(budget);
        });

        group.MapPost("/", async (BudgetRequest request, BudgetService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var budget = new Budget
            {
                Id = Ulid.NewUlid(),
                CreatorUserId = userId,
                CategoryId = request.CategoryId,
                LimitAmount = request.LimitAmount,
                Period = request.Period,
                StartsAt = request.StartsAt,
                EndsAt = request.EndsAt
            };
            var created = await service.CreateAsync(budget);
            return Results.Created($"/api/budgets/{created.Id}", created);
        });

        group.MapPut("/{id}", async (Ulid id, BudgetRequest request, BudgetService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var updated = new Budget
            {
                CategoryId = request.CategoryId,
                LimitAmount = request.LimitAmount,
                Period = request.Period,
                StartsAt = request.StartsAt,
                EndsAt = request.EndsAt
            };
            var result = await service.UpdateAsync(id, userId, updated);
            return result is null ? Results.NotFound() : Results.Ok(result);
        });

        group.MapDelete("/{id}", async (Ulid id, BudgetService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var deleted = await service.DeleteAsync(id, userId);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}