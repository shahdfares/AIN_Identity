//using AIN.Core.Entities.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.Entities.Reports
{
    public class Share : BaseEntity<Guid>
    {
        public Guid ReportId { get; set; }
        public virtual required Report Report { get; set; }

        public  required string UserId { get; set; }
      //  public virtual required ApplicationUser User { get; set; }

        public DateTime SharedAt { get; set; } = DateTime.UtcNow;
    }
}
