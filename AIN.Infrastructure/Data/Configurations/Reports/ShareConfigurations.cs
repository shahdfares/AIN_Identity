using AIN.Core.Entities.Reports;
using AIN.Infrastructure.Data.Configurations.BaseConfigurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIN.Infrastructure.Data.Configurations.Reports
{
    internal class ShareConfigurations : BaseEntityConfigurations<Share, Guid>
    {
        public override void Configure(EntityTypeBuilder<Share> builder)
        {
            base.Configure(builder);

         //   builder.HasIndex(sh => new {sh.ReportId, sh.UserId}).IsUnique();

            builder.Property(sh => sh.SharedAt).HasDefaultValueSql("GETUTCDATE()");
           

            builder.HasOne(sh => sh.Report)
               .WithMany()
               .HasForeignKey(sh => sh.ReportId);

            builder.Property(sh => sh.UserId)
                .IsRequired();
        }
    }
}
