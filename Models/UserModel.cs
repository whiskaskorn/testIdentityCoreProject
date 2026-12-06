using Microsoft.AspNetCore.Identity;

namespace testIdentity.Api.Models;

public class AppUser : IdentityUser
{
    public DateTime CreatedAtUtc  { get; set; } = DateTime.UtcNow;
}