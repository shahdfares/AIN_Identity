using AIN.Core.Entities.Communities;
using AIN.Core.Entities.Reports;
using NetTopologySuite.Geometries;

namespace AIN.Core.Entities.Locations
{
    public class Location : BaseEntity<Guid>
    {
        public string Town { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;

        public Point Coordinates { get; set; } = null!;                // GEOGRAPHY point (Latitude & Longitude)
       
        public Guid ReportId { get; set; }
        public virtual Report Report { get; set; } = null!;

        public Guid MemberId { get; set; }
        public virtual CommunityMember Member { get; set; } = null!;

    }
}
