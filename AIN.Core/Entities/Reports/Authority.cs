using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.Entities.Reports
{
    public class Authority : BaseEntity<Guid>
    {
        public required string Name { get; set; } 
        public required string Department { get; set; } 
        public required string Email { get; set; } 
       
    }
}
