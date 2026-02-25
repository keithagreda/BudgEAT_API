using Microsoft.AspNetCore.Identity;

namespace BudgEAT_API.Models;

public class AppUser : IdentityUser<Ulid>
{
    public AppUser()
    {
        Id = Ulid.NewUlid(); // ensure ID is always set
    }
    
    public string DisplayName { get; set; } = string.Empty;
}