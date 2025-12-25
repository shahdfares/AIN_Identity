using AIN.Core.Entities.Attachments;
using AIN.Infrastructure.Data.Configurations.BaseConfigurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Infrastructure.Data.Configurations.Attachments
{
    internal class AttachmentConfigurations : BaseEntityConfigurations<Attachment, Guid>
    {
        public override void Configure(EntityTypeBuilder<Attachment> builder)
        {
            base.Configure(builder);

            builder.HasOne(a => a.Report)
                .WithOne(a => a.Attachment)
                .HasForeignKey<Attachment>(a => a.ReportId);
        }

    }
}
