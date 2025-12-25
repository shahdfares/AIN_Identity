using AIN.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIN.Infrastructure.Data.Configurations.BaseConfigurations
{
    public class BaseAuditableEntityConfigurations<TEntity, TKey> : BaseEntityConfigurations<TEntity, TKey>
        where TEntity : BaseAuditableEntity<TKey>
        where TKey : IEquatable<TKey>

    {
        public override void Configure(EntityTypeBuilder<TEntity> builder)
        {
            base.Configure(builder);

            builder.Property(c => c.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            builder.Property(c => c.LastModifiedAt).HasDefaultValueSql("GETUTCDATE()");
        }
    }
}
