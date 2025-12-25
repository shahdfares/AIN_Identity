using System.ComponentModel.DataAnnotations;

namespace AIN.Core.DTOs.Identity
{
    public record ForgotPasswordDto
    {
        [EmailAddress]
        public required string Email { get; set; }
    }
}
