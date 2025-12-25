using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.Entities.Categories
{
    public class SubCategory : BaseEntity<Guid>
    {
        public required string Name { get; set; } 
        public string? Description { get; set; }

        public virtual ICollection<CategorySubCategory> CategorySubCategories { get; set; } = new List<CategorySubCategory>();
    }
}
