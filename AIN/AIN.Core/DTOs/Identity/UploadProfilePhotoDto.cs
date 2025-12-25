using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace AIN.Core.DTOs.Identity
{
    public class UploadProfilePhotoDto
    {
        [EmailAddress]
        public required string Email { get; set; }
        public required IFormFile ProfilePhoto { get; set; }
    }
}
