using Microsoft.AspNetCore.Identity;

namespace Pharmacy.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public string? FullName { get; set; }
}
