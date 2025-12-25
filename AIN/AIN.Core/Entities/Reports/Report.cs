using AIN.Core.Entities.Attachments;
using AIN.Core.Entities.Categories;
using AIN.Core.Entities.Enums;
using AIN.Core.Entities.Locations;

namespace AIN.Core.Entities.Reports
{
    public class Report : BaseAuditableEntity<Guid>
    {
        public required string Title { get; set; } 
        public required string Description { get; set; }

        public ReportStatus Status { get; set; } = ReportStatus.UnderReview;
        public ReportVisibility Visibility { get; set; } = ReportVisibility.Public;

        // Navigation property
        public Guid SubCategoryId { get; set; }
        public virtual SubCategory SubCategory { get; set; } = null!;
        public virtual Attachment Attachment { get; set; } = null!;
        public Guid LocationId { get; set; }
        public virtual Location Location { get; set; } = null!;             // null-forgiving operator
        public Guid? RoutedAuthorityId { get; set; }
        public virtual Authority? RoutedAuthority { get; set; }

    }
}
