//using AIN.Core.Entities.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.Entities
{
    public abstract class BaseAuditableEntity<TKey> : BaseEntity<TKey>
        where TKey : IEquatable<TKey>
    {

        // Navigational Property
        public string CreatedById { get; set; } = null!;
       // public virtual ApplicationUser CreatedBy { get; set; } = null!;
      
        public string? LastModifiedById { get; set; } = null!;
        
      //  public virtual ApplicationUser LastModifiedBy { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastModifiedAt { get; set; } = DateTime.UtcNow;
    }
}
