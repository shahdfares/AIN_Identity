using AIN.Core.DTOs.LookUp;
using AIN.Core.Entities.Categories;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.DTOs.Helper
{
    public class RequestedCategoryNameResolver : IValueResolver<SubCategory, SubCategoryToReturnDto, string>
    {
        public string Resolve(SubCategory source, SubCategoryToReturnDto destination,
            string destMember, ResolutionContext context)
        {
            if (context.Items.TryGetValue("RequestedCategoryId", out var categoryIdObj) &&
                categoryIdObj is Guid requestedCategoryId)
            {
                var relation = source.CategorySubCategories
                    .FirstOrDefault(csc => csc.CategoryId == requestedCategoryId);

                return relation?.Category?.Name ?? "Unknown";
            }

            return "Unknown";
        }
    }
}

