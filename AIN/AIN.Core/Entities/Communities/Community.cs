//using AIN.Core.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.Entities.Communities
{
    public class Community : BaseAuditableEntity<Guid>
    {
        public required string  Name { get; set; }
        public string? Description { get; set; }
        

    }
}
