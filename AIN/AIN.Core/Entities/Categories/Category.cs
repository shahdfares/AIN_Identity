using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AIN.Core.Entities.Categories
{
    public class Category : BaseEntity<Guid>
    {
        public required string Name { get; set; } 
        public string? Description { get; set; }

    }

}
