using Microsoft.AspNetCore.Identity;

namespace EvenUp.Data;

public sealed class AppUser : IdentityUser
{
    public string DisplayName { get; set; } = "";
}
