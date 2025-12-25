//using AIN.Core.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.Entities.Reports
{
    public class Comments : BaseAuditableEntity<Guid>
    {
        public string? Content { get; set; }   

        public bool IsDeleted { get; set; } = false;

        // Navigation Properties
        public Guid? ReportId { get; set; }
        public virtual Report? Report { get; set; }

       

    }
}
