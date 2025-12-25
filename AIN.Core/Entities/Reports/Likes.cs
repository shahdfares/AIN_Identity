//using AIN.Core.Entities.Identity;

namespace AIN.Core.Entities.Reports
{
    public class Likes : BaseEntity<Guid>
    {
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigational Properties
        public Guid ReportId { get; set; }
        public required virtual Report Report { get; set; }

         public required string UserId { get; set; }
        // public required virtual ApplicationUser User { get; set; }
    }
}
