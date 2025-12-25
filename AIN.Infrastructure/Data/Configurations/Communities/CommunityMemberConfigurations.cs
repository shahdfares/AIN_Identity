using AIN.Core.Entities.Communities;
using AIN.Core.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIN.Infrastructure.Data.Configurations.Communities
{
    public class CommunityMemberConfigurations : IEntityTypeConfiguration<CommunityMember>
    {
        public void Configure(EntityTypeBuilder<CommunityMember> builder)
        {

            builder.Property(p => p.Role)
              .HasConversion(OStatus => OStatus.ToString(),
                              OStatus => (CommunityRole)Enum.Parse(typeof(CommunityRole), OStatus));

            builder.Property(c => c.JoinedAt).HasDefaultValueSql("GETUTCDATE()");

            builder.Property(c => c.LastLocationUpdatedAt).HasDefaultValueSql("GETUTCDATE()");

            //builder.HasKey(cm => new { cm.CommunityId, cm.UserId });

            builder.Property(c => c.UserId)
                .IsRequired();

            builder.HasOne(cm => cm.Community)
                .WithMany()
                .HasForeignKey(cm => cm.CommunityId);
           

            builder.HasOne(p => p.LastLocation)
                   .WithOne(p => p.Member)
                   .HasForeignKey<CommunityMember>(p => p.LastLocationId);

        }
    }
}
