// Endpoints/WalletEndpoints.cs

using System.Security.Claims;
using BudgEAT_API.DTOs.WalletDtos;
using BudgEAT_API.Extensions;
using BudgEAT_API.Models;
using BudgEAT_API.Services;

namespace BudgEAT_API.Endpoints;

public static class WalletEndpoints
{
    public static void MapWalletEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/wallets").RequireAuthorization();

        group.MapGet("/", async (WalletService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var wallets = await service.GetAllAsync(userId);
            return Results.Ok(wallets);
        });

        group.MapGet("/{id}", async (Ulid id, WalletService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var wallet = await service.GetByIdAsync(id, userId);
            return wallet is null ? Results.NotFound() : Results.Ok(wallet);
        });

        group.MapPost("/", async (WalletRequest request, WalletService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var wallet = new Wallet
            {
                Id = Ulid.NewUlid(),
                CreatorUserId = userId,
                Name = request.Name,
                Balance = request.InitialBalance,
            };
            var created = await service.CreateAsync(wallet);
            return Results.Created($"/api/wallets/{created.Id}", created);
        });

        group.MapPut("/{id}", async (Ulid id, WalletRequest request, WalletService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var updated = new Wallet { Name = request.Name};
            var result = await service.UpdateAsync(id, userId, updated);
            return result is null ? Results.NotFound() : Results.Ok(result);
        });

        group.MapDelete("/{id}", async (Ulid id, WalletService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var deleted = await service.DeleteAsync(id, userId);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}