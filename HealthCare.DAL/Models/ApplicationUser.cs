using Microsoft.AspNetCore.Identity;

namespace HealthCare.DAL.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}
