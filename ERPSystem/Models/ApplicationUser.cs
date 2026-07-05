using Microsoft.AspNetCore.Identity;

namespace ERPSystem.Models
{
    public class ApplicationUser: IdentityUser
    {
        public string? ProfilePhoto { get; set; }
    }
}
