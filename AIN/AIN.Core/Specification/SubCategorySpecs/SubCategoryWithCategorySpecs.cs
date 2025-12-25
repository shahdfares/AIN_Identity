using AIN.Core.Entities.Categories;

namespace AIN.Core.Specification.SubCategorySpecs
{
    public class SubCategoryWithCategorySpecs : BaseSpecification<SubCategory, Guid>
    {

        private readonly Guid? _requestedCategoryId;

        // Filtration
        public SubCategoryWithCategorySpecs(CategoryWithSubcategoriesSpecParams specsParams)
            : base(p => (!specsParams.CategoryId.HasValue ||
                     p.CategorySubCategories.Any(csc => csc.CategoryId == specsParams.CategoryId.Value)))
        {
            _requestedCategoryId = specsParams.CategoryId!.Value;
            ApplyInclude();
        }
       
        public SubCategoryWithCategorySpecs(Guid? categoryId)
            : base(p => p.CategorySubCategories.Any(csc => csc.CategoryId == categoryId))
        {
            ApplyInclude();
        }
        private void ApplyInclude()
        {           
            IncludeStrings.Add("CategorySubCategories.Category");
        }
    }
}
