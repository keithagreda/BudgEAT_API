using System.Security.Claims;
using BudgEAT_API.DTOs.WalletDtos;
using BudgEAT_API.Extensions;
using BudgEAT_API.Models;
using BudgEAT_API.Services;

namespace BudgEAT_API.Endpoints;

// Endpoints/CategoryEndpoints.cs

public static class CategoryEndpoints
{
    public static void MapCategoryEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/categories").RequireAuthorization();

        group.MapGet("/", async (CategoryService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var categories = await service.GetAllAsync(userId);
            return Results.Ok(categories);
        });

        group.MapGet("/{id}", async (Ulid id, CategoryService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var category = await service.GetByIdAsync(id, userId);
            return category is null ? Results.NotFound() : Results.Ok(category);
        });

        group.MapPost("/", async (CategoryRequest request, CategoryService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var category = new Category
            {
                Id = Ulid.NewUlid(),
                CreatorUserId = userId,
                Name = request.Name,
                Icon = request.Icon
            };
            var created = await service.CreateAsync(category);
            return Results.Created($"/api/categories/{created.Id}", created);
        });

        group.MapPut("/{id}", async (Ulid id, CategoryRequest request, CategoryService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var updated = new Category { Name = request.Name, Icon = request.Icon };
            var result = await service.UpdateAsync(id, userId, updated);
            return result is null ? Results.NotFound() : Results.Ok(result);
        });

        group.MapDelete("/{id}", async (Ulid id, CategoryService service, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var deleted = await service.DeleteAsync(id, userId);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}