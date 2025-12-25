using AIN.Core.Entities.Enums;

namespace AIN.Core.DTOs.Identity.profile
{
    public class ProfileToReturnDto
    {
        public required string Id { get; set; }
        public required string DisplayName { get; set; }
        public required string UserName { get; set; }
        public required string Email { get; set; }

        public required string SSN { get; set; }
        
        public required string ProfilePhotoUrl { get; set; }
       
        public int TrustPoints { get; set; } = 0;

        public string Badge { get; set; } = null!;
    }
}
