using Microsoft.AspNetCore.Identity;

namespace CompanyManagement.Domain.Entities;

public class User : IdentityUser<Guid>
{
    public string DisplayName { get; set; } = null!;
}
