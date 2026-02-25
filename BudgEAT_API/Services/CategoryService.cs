using BudgEAT_API.Data;
using BudgEAT_API.Models;
using Microsoft.EntityFrameworkCore;

namespace BudgEAT_API.Services;

public class CategoryService(AppDbContext context)
{
    public async Task<List<Category>> GetAllAsync(Ulid userId)
    {
        // Returns both system defaults (null UserId) and user's own categories
        return await context.Categories
            .Where(c => c.CreatorUserId == null || c.CreatorUserId == userId)
            .ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(Ulid id, Ulid userId)
    {
        return await context.Categories
            .FirstOrDefaultAsync(c => c.Id == id && (c.CreatorUserId == null || c.CreatorUserId == userId));
    }

    public async Task<Category> CreateAsync(Category category)
    {
        context.Categories.Add(category);
        await context.SaveChangesAsync();
        return category;
    }

    public async Task<Category?> UpdateAsync(Ulid id, Ulid userId, Category updated)
    {
        var category = await context.Categories
            .FirstOrDefaultAsync(c => c.Id == id && c.CreatorUserId == userId); // can't edit system defaults
        if (category is null) return null;

        category.Name = updated.Name;
        category.Icon = updated.Icon;

        await context.SaveChangesAsync();
        return category;
    }

    public async Task<bool> DeleteAsync(Ulid id, Ulid userId)
    {
        var category = await context.Categories
            .FirstOrDefaultAsync(c => c.Id == id && c.CreatorUserId == userId); // can't delete system defaults
        if (category is null) return false;

        context.Categories.Remove(category);
        await context.SaveChangesAsync();
        return true;
    }
}