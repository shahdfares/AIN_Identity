using System.ComponentModel.DataAnnotations;

namespace AIN.Core.DTOs.Identity
{
    public record LoginDto
    {
        [EmailAddress]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Password is Required")]
        [MinLength(5, ErrorMessage = "Minimum Password Length is 5")]
        public required string Password { get; set; }
    }
}
