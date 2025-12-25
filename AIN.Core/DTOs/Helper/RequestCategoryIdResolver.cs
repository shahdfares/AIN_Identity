using AIN.Core.DTOs.LookUp;
using AIN.Core.Entities.Categories;
using AutoMapper;

namespace AIN.Core.DTOs.Helper
{
    public class RequestCategoryIdResolver : IValueResolver<SubCategory, SubCategoryToReturnDto, Guid>
    {
        public Guid Resolve(SubCategory source, SubCategoryToReturnDto destination, Guid destMember, ResolutionContext context)
        {
            if (context.Items.TryGetValue("RequestedCategoryId", out var categoryIdObj) &&
                categoryIdObj is Guid requestedCategoryId)
            {
                return requestedCategoryId;
            }
           

            return Guid.Empty;
        }
    }
}
