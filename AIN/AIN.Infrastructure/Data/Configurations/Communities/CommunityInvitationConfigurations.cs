using AIN.Core.Entities.Communities;
using AIN.Core.Entities.Enums;
using AIN.Infrastructure.Data.Configurations.BaseConfigurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIN.Infrastructure.Data.Configurations.Communities
{
    internal class CommunityInvitationConfigurations : BaseEntityConfigurations<CommunityInvitation, Guid>
    {
        public override void Configure(EntityTypeBuilder<CommunityInvitation> builder)
        {
            base.Configure(builder);

            builder.Property(ci =>ci.Status)
              .HasConversion(OStatus => OStatus.ToString(),
                              OStatus => (InvitationStatus)Enum.Parse(typeof(InvitationStatus), OStatus));

            builder.Property(ci => ci.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            builder.Property(ci => ci.RespondedAt).HasDefaultValueSql("GETUTCDATE()");

            // Relationships

            builder.HasOne(ci => ci.Community)
                 .WithMany()
                 .HasForeignKey(ci => ci.CommunityId);

            builder.Property(ci => ci.SenderId)
                  .IsRequired();
           
                
        }
    }
}
