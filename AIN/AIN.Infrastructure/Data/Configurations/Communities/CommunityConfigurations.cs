using AIN.Core.Entities.Communities;
using AIN.Infrastructure.Data.Configurations.BaseConfigurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIN.Infrastructure.Data.Configurations.Communities
{
    internal class CommunityConfigurations : BaseAuditableEntityConfigurations<Community, Guid>
    {
        public override void Configure(EntityTypeBuilder<Community> builder)
        {
            base.Configure(builder);

            builder.Property(c => c.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            builder.Property(c => c.LastModifiedAt).HasDefaultValueSql("GETUTCDATE()");


           builder.Property(cm => cm.CreatedById)
               .HasColumnName("OwnerId")
               .IsRequired();

        }
    }
}
