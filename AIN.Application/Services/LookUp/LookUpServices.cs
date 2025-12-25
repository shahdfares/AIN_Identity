using AIN.Core.Contracts.Repository;
using AIN.Core.Contracts.Services.LookUp;
using AIN.Core.DTOs.LookUp;
using AIN.Core.Entities.Categories;
using AIN.Core.Specification.SubCategorySpecs;
using AutoMapper;

namespace AIN.Application.ServicesManager.LookUp
{
    public class LookUpServices(IUnitOfWork _unitOfWork, IMapper _mapper) : ILookUpServices
    {
        
        public async Task<IReadOnlyList<Category>> GetCategoryAsync()
                => await _unitOfWork.GetRepository<Category, Guid>().GetAllAsync();

        public async Task<IReadOnlyList<SubCategoryToReturnDto>> GetSubCategoryAsync(CategoryWithSubcategoriesSpecParams specsParams)
        {
           
            var specs = new SubCategoryWithCategorySpecs(specsParams.CategoryId);

            var subCategories = await _unitOfWork.GetRepository<SubCategory, Guid>().GetAllWithSpecAsync(specs);

            var result = _mapper.Map<List<SubCategoryToReturnDto>>(
             subCategories.ToList(),
             opt =>
             {
                 opt.Items["RequestedCategoryId"] = specsParams.CategoryId;       // The Key
             });

            return result.AsReadOnly();
        }
    }
}
