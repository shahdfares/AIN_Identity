using AIN.Core.Entities.Communities;
//using AIN.Core.Entities.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.Entities.Notifications
{
    public class AppNotification : BaseEntity<Guid>
    {
        public required string Title { get; set; } 
        public required string Content { get; set; } 
        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public required string UserId { get; set; }
       // public virtual required ApplicationUser User { get; set; }


    }
}
