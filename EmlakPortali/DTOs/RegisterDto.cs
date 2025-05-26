using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.DTOs
{
    public class RegisterDto
    {
        [Required]
        public string UserName { get; set; }

        public string FullName { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
