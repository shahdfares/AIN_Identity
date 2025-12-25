using System.ComponentModel.DataAnnotations;

namespace AIN.Core.DTOs.Identity
{
    public class VerifyOtpDto
    {
        [EmailAddress]
        public required string Email { get; set; }

        public required string OtpCode { get; set; }
    }
}
