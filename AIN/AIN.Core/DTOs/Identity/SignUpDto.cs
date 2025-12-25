using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace AIN.Core.DTOs.Identity
{
    public class SignUpDto
    {
        [Display(Name = "Display Name")]
        public required string DisplayName { get; set; }
        public required string UserName { get; set; }

        [EmailAddress]
        public required string Email { get; set; }

        [Phone]
        public required string PhoneNumber { get; set; }

        public required string SSN { get; set; }

        [DataType(DataType.Password)]
        public required string Password { get; set; }

        [Display(Name = "Confirm Password")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Confirm Password doesn't match with Password")]
        public required string ConfirmPassword { get; set; }

        public required IFormFile IDCardFront { get; set; }
        public required IFormFile IDCardBack { get; set; }
    }
}
