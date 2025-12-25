using AIN.Core.Entities.Categories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIN.Infrastructure.Data.Configurations.Categories
{
    public class CategorySubCategoryConfigurations : IEntityTypeConfiguration<CategorySubCategory>
    {
        public void Configure(EntityTypeBuilder<CategorySubCategory> builder)
        {

            builder.HasKey(k => new {k.CategoryId, k.SubCategoryId});

           builder.HasOne(k => k.Category)
               .WithMany()
               .HasForeignKey(k => k.CategoryId);

        }
    }
}
