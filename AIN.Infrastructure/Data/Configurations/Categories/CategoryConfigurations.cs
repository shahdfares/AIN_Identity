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
    internal class CategoryConfigurations :BaseEntityConfigurations<Category, Guid>
    {
        public override void Configure(EntityTypeBuilder<Category> builder)
        {
            base.Configure(builder);

            builder.Property( c => c.Name).IsRequired();
            builder.Property(c => c.Description).HasMaxLength(1000);
        }
    }
}
