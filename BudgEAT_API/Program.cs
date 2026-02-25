using BudgEAT_API.Data;
using BudgEAT_API.Endpoints;
using BudgEAT_API.Models;
using BudgEAT_API.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// OpenAPI
builder.Services.AddOpenApi();

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity


builder.Services.AddIdentityApiEndpoints<AppUser>(options =>
    {
        options.Tokens.AuthenticatorTokenProvider = TokenOptions.DefaultAuthenticatorProvider;
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.SignIn.RequireConfirmedEmail = false;
    })
    .AddEntityFrameworkStores<AppDbContext>();

builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
{
    options.TokenLifespan = TimeSpan.FromHours(8);
});

builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

// Services
builder.Services.AddScoped<WalletService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<TransactionService>();
builder.Services.AddScoped<TransferService>();
builder.Services.AddScoped<BudgetService>();
builder.Services.AddScoped<RecurringTransactionService>();


AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", false);

var app = builder.Build();

// Middleware

app.UseHttpsRedirection();
app.MapGroup("/api/auth")
    .MapIdentityApi<AppUser>();

// API Docs (dev only)
if (app.Environment.IsDevelopment())
{
    
    using var scope = app.Services.CreateScope();

    app.MapOpenApi();
    app.MapScalarApiReference();
}


// Endpoints
app.MapWalletEndpoints();
app.MapCategoryEndpoints();
app.MapTransactionEndpoints();
app.MapTransferEndpoints();
app.MapBudgetEndpoints();
app.MapRecurringTransactionEndpoints();

app.Run();