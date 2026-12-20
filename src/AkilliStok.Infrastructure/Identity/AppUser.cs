using Microsoft.AspNetCore.Identity;

namespace AkilliStok.Infrastructure.Identity;

public class AppUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public AppUser()
    {
        Id = Guid.CreateVersion7();
    }
}