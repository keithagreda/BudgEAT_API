// Endpoints/TransferEndpoints.cs

using System.Security.Claims;
using BudgEAT_API.DTOs.WalletDtos;
using BudgEAT_API.Extensions;
using BudgEAT_API.Models;
using BudgEAT_API.Services;

namespace BudgEAT_API.Endpoints;

public static class TransferEndpoints
{
    public static void MapTransferEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/transfers").RequireAuthorization();

        group.MapGet("/", async (TransferService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var transfers = await service.GetAllAsync(userId);
            return Results.Ok(transfers);
        });

        group.MapGet("/{id}", async (Ulid id, TransferService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var transfer = await service.GetByIdAsync(id, userId);
            return transfer is null ? Results.NotFound() : Results.Ok(transfer);
        });

        group.MapPost("/", async (TransferRequest request, TransferService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var transfer = new Transfer
            {
                Id = Ulid.NewUlid(),
                CreatorUserId = userId,
                FromWalletId = request.FromWalletId,
                ToWalletId = request.ToWalletId,
                Amount = request.Amount,
                Note = request.Note,
                TransferredAt = request.TransferredAt ?? DateTimeOffset.UtcNow
            };

            try
            {
                var created = await service.CreateAsync(transfer);
                return Results.Created($"/api/transfers/{created.Id}", created);
            }
            catch (Exception ex)
            {
                return Results.BadRequest(ex.Message);
            }
        });

        group.MapDelete("/{id}", async (Ulid id, TransferService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var deleted = await service.DeleteAsync(id, userId);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}