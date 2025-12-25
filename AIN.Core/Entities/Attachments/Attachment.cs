using AIN.Core.Entities.Reports;

namespace AIN.Core.Entities.Attachments
{
    public class Attachment : BaseEntity<Guid>
    {
        public required string FileName { get; set; } 
        public required string FilePath { get; set; } 
        public required string FileSize { get; set; } 

        // Navigational Property
        public Guid ReportId { get; set; }
        public virtual Report Report { get; set; } = null!;
    }
}
