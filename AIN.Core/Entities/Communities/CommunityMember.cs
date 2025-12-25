using AIN.Core.Entities.Enums;
//using AIN.Core.Entities.Identity;
using AIN.Core.Entities.Locations;


namespace AIN.Core.Entities.Communities
{
    public class CommunityMember : BaseEntity<Guid>
    {
        
        public Guid CommunityId { get; set; }
        public virtual required Community Community { get; set; }

        public required string UserId { get; set; } 
      //  public virtual required ApplicationUser User { get; set; }

        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        public Guid LastLocationId { get; set; }
        public virtual Location LastLocation { get; set; } = null!;

        public CommunityRole Role { get; set; } = CommunityRole.Member;

        public DateTime LastLocationUpdatedAt { get; set; } = DateTime.UtcNow;


    }
}
