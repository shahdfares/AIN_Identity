using AIN.Core.Contracts.Repository;
using AIN.Core.Entities.Identity;
using AIN.Infrastructure.Identity.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AIN.Infrastructure.Data
{
    public class AINContextInitializer(AINDbContext _dbContext,
        AINIdentityDbContext _identity,
        UserManager <ApplicationUser> _userManager) : IAINContextInitializer

    {
       
        public async Task UpdateDatabaseAsync()
        {
            var pendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync();

            if (pendingMigrations.Any())
            
                await _dbContext.Database.MigrateAsync();       // Update-Database


            await _identity.Database.MigrateAsync();

        }

        public async Task SeedAsync()
        {

            // if (_dbContext.Category?.Count() == 0)
            // {
            //
            //     var categoryData = File.ReadAllText("../AIN.Infrastructure/Data/DataSeeds/Category.json");
            //     var categoriesDto = JsonSerializer.Deserialize<List<CategorySeedDto>>(categoryData);
            //
            //     if (categoriesDto?.Count() > 0)
            //     {
            //         var categories = categoriesDto.Select(c => new Category
            //         {
            //             Id = new Guid(),
            //             Name = c.Name,
            //             Description = c.Description,
            //         });
            //
            //         foreach (var category in categories)
            //         {
            //             _dbContext.Set<Category>().Add(category);
            //         }
            //         await _dbContext.SaveChangesAsync();
            //     }
            // }
            //
            //
            // if (_dbContext.SubCategory?.Count() == 0)
            // {
            //
            //     var subCategoryData = File.ReadAllText("../AIN.Infrastructure/Data/DataSeeds/SubCategory.json");
            //     var subCategoriesDto = JsonSerializer.Deserialize<List<SubCategorySeedDto>>(subCategoryData);
            //
            //     if (subCategoriesDto?.Count() > 0)
            //     {
            //         var subCategories = subCategoriesDto.Select(c => new SubCategory
            //         {
            //             Id = new Guid(),
            //             Name = c.Name,
            //         });
            //
            //         foreach (var subCategory in subCategories)
            //         {
            //             _dbContext.Set<SubCategory>().Add(subCategory);
            //         }
            //         await _dbContext.SaveChangesAsync();
            //     }
            // }
            //
            // if (_dbContext.CategorySubCategory?.Count() == 0)
            // {
            //
            //     var categorySubCategoryData = File.ReadAllText("../AIN.Infrastructure/Data/DataSeeds/CategorySubCategory.json");
            //     var categorySubCategories = JsonSerializer.Deserialize<List<CategorySubCategory>>(categorySubCategoryData);
            //
            //     if (categorySubCategories?.Count() > 0)
            //     {
            //         foreach (var categorySubCategory in categorySubCategories)
            //         {
            //             _dbContext.Set<CategorySubCategory>().Add(categorySubCategory);
            //         }
            //         await _dbContext.SaveChangesAsync();
            //     }
            // }

            #region Identity Seeding 

              if (_userManager.Users.Count() == 0)
              {
                  var user = new ApplicationUser
                  {
                      DisplayName = "Shahd Fares",
                      Email = "shahdfares708@gmail.com",
                      UserName = "shahd_fares",
                      PhoneNumber = "01235452762",
                      SSN = "123456789",
                      IDCardBackUrl = string.Empty,
                      IDCardFrontUrl = string.Empty,
                      ProfilePhotoUrl = string.Empty,
                      ConfirmPassword = string.Empty,
                      TrustPoints = 100
                  };
            
                  await _userManager.CreateAsync(user, "P@ssw0rd");
              }

            #endregion


        }
    }
}
