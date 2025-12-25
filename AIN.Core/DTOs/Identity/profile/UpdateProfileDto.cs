using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace AIN.Core.DTOs.Identity.profile
{
    public class UpdateProfileDto
    {
        [Display(Name = "Display Name")]
        public  string? DisplayName { get; set; }

        [Phone]
        public string? PhoneNumber { get; set; }

        public IFormFile? ProfilePhoto { get; set; }

    }
}
