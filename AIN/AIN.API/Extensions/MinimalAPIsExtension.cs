using AIN.API.Errors;
using AIN.Core.Contracts.Services.LookUp;
using AIN.Core.Specification.SubCategorySpecs;

namespace AIN.API.Extensions
{
    public static class MinimalAPIsExtension
    {
        public static WebApplication MinimalAPI(this WebApplication app)
        {

            app.MapGet("/api/lookup/categories", async (ILookUpServices _lookUpService) =>
            {
                var allCategories = await _lookUpService.GetCategoryAsync();

                return allCategories != null
                ? Results.Ok(allCategories)
                : Results.NotFound(new ApiResponse(404));
            })
                .WithTags("Look-Up");         // Grouping

            app.MapGet("/api/lookup/subcategories/{categoryId}", async (Guid? categoryId, ILookUpServices _lookUpService) =>
            {
                if (categoryId == Guid.Empty)
                    return Results.BadRequest(new ApiResponse(400));

                var specs = new CategoryWithSubcategoriesSpecParams
                {
                    CategoryId = categoryId
                };

                var getSubCategory = await _lookUpService.GetSubCategoryAsync(specs);

                return getSubCategory != null
                ? Results.Ok(getSubCategory)
                : Results.NotFound(new ApiResponse(404));
            })
                .WithTags("Look-Up");         // Grouping
               /* .WithSummary("Get subcategories by category ID")*/

            return app;
        }
    }
}
