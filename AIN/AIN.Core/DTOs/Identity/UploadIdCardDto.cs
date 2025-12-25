using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace AIN.Core.DTOs.Identity
{
    public class UploadIdCardDto
    {
        [EmailAddress]
        public required string Email { get; set; }
        public required IFormFile IDCardFront { get; set; }
        public required IFormFile IDCardBack { get; set; }
    }
}
