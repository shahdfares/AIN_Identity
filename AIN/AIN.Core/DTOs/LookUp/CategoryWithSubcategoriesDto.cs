using AIN.Core.Entities.Categories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.DTOs.LookUp
{
    public class CategoryWithSubcategoriesDto
    {
        public Guid CategoryId { get; set; }
        public string Category { get; set; } = null!;

        public Guid SubCategoryId { get; set; }
        public string SubCategory { get; set; } = null!;

    }
}
