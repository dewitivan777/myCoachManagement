using Microsoft.AspNetCore.Identity;

namespace MyCoachManagement.Infrastructure.Data;

public class ApplicationUser : IdentityUser
{
    public int? TenantId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
}
