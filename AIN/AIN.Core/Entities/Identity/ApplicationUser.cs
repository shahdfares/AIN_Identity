using AIN.Core.Entities.Enums;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIN.Core.Entities.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public required string DisplayName { get; set; }

        public required string SSN { get; set; }

        [NotMapped]
        public required string ConfirmPassword { get; set; }

        public required string IDCardFrontUrl { get; set; }
        public required string IDCardBackUrl { get; set; }
        public required string ProfilePhotoUrl { get; set; }

        public string? OtpCode { get; set; }
        public DateTime? OtpExpiryTime { get; set; }

        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }

        public int TrustPoints { get; set; } = 0;

        public TrustBadge Badge { get; set; } = TrustBadge.Newcomer;
    }
}
