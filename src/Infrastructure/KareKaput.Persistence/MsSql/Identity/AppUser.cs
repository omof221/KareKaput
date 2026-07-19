using Microsoft.AspNetCore.Identity;

namespace KareKaput.Persistence.MsSql.Identity;

public class AppUser : IdentityUser
{
    public string? DisplayName { get; set; }
}
