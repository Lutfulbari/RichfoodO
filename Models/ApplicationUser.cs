using Microsoft.AspNetCore.Identity;

namespace Richfood.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}
