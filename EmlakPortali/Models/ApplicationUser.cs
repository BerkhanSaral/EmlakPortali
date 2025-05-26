using Microsoft.AspNetCore.Identity;

namespace EmlakPortali.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public string? PhotoUrl { get; set; }

        public ICollection<Property> Properties { get; set; }

    }
}

