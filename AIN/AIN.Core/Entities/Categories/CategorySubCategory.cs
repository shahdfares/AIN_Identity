using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.Entities.Categories
{
    public class CategorySubCategory
    {
        // Navigation Properties
        public Guid CategoryId { get; set; }
        public virtual Category? Category { get; set; } 

        public Guid SubCategoryId { get; set; }
        public virtual SubCategory? SubCategory { get; set; } 

    }
}
