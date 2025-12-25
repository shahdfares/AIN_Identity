using AIN.Core.DTOs.LookUp;
using AIN.Core.Entities.Categories;
using AIN.Core.Specification.SubCategorySpecs;

namespace AIN.Core.Contracts.Services.LookUp
{
    public interface ILookUpServices
    {
        Task<IReadOnlyList<Category>> GetCategoryAsync();
        Task<IReadOnlyList<SubCategoryToReturnDto>> GetSubCategoryAsync(CategoryWithSubcategoriesSpecParams specsParam);
    }
}
