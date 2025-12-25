using AIN.Core.Entities.Enums;
using AIN.Core.Entities.Reports;
using AIN.Infrastructure.Data.Configurations.BaseConfigurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIN.Infrastructure.Data.Configurations.Reports
{
    internal class ReportConfigurations : BaseAuditableEntityConfigurations<Report, Guid>
    {
        public override void Configure(EntityTypeBuilder<Report> builder)
        {
            base.Configure(builder);

            builder.Property(p => p.Title).HasMaxLength(5000).IsRequired();
            builder.Property(p => p.Description).HasMaxLength(100000).IsRequired();

            builder.Property(p => p.Status)
               .HasConversion( OStatus => OStatus.ToString(),
                               OStatus => (ReportStatus)Enum.Parse(typeof(ReportStatus), OStatus));

            builder.Property(p => p.Visibility)
            .HasConversion(OStatus => OStatus.ToString(),
                           OStatus => (ReportVisibility)Enum.Parse(typeof(ReportVisibility), OStatus));

            builder.HasOne(p => p.SubCategory)
                   .WithMany()
                   .HasForeignKey(p => p.SubCategoryId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Location)
                   .WithOne(p => p.Report)
                   .HasForeignKey<Report>(p => p.LocationId);


            builder.Property(p => p.CreatedById)
                 .IsRequired();

            builder.HasOne(p => p.RoutedAuthority)
                .WithMany()
                .HasForeignKey(p => p.RoutedAuthorityId);
                


        }
    }
}
