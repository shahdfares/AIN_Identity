using AIN.Core.Entities.Categories;
using AIN.Infrastructure.Data.Configurations.BaseConfigurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Infrastructure.Data.Configurations.Categories
{
    internal class SubCategoryConfigurations : BaseEntityConfigurations<SubCategory, Guid>
    {
        public override void Configure(EntityTypeBuilder<SubCategory> builder)
        {
            base.Configure(builder);

            builder.Property(s => s.Name).HasMaxLength(100).IsRequired();
    
        }
    }
}
