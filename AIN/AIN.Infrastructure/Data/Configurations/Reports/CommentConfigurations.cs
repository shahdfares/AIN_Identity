using AIN.Core.Entities.Reports;
using AIN.Infrastructure.Data.Configurations.BaseConfigurations;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIN.Infrastructure.Data.Configurations.Reports
{
    internal class CommentConfigurations : BaseAuditableEntityConfigurations<Comments, Guid>
    {
        public override void Configure(EntityTypeBuilder<Comments> builder)
        {
            base.Configure(builder);

            builder.HasOne(c => c.Report)
                .WithMany()
                .HasForeignKey(c => c.ReportId);


            builder.Property(c => c.CreatedById)
                .IsRequired();
               
        }
    }

}
