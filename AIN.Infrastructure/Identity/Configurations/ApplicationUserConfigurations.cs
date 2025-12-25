using AIN.Core.Entities.Enums;
using AIN.Core.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIN.Infrastructure.Identity.Configurations
{
    public class ApplicationUserConfigurations : IEntityTypeConfiguration<ApplicationUser> 
    {
         public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {


            builder.Property(p => p.Badge)
               .HasConversion(OStatus => OStatus.ToString(),
                               OStatus => (TrustBadge)Enum.Parse(typeof(TrustBadge), OStatus));

            builder.Property(au => au.DisplayName)
            .IsRequired()
            .HasMaxLength(150);
       
            builder.HasIndex(au => au.DisplayName);
       
            builder.Property(au => au.SSN)
              .IsRequired()
              .HasMaxLength(14);

            builder.HasIndex(au => au.SSN).IsUnique();

            builder.Property(au => au.Email)
               .IsRequired()
               .HasMaxLength(100);

            builder.HasIndex(au => au.Email)
               .IsUnique();

            builder.Property(au => au.UserName)
              .IsRequired()
              .HasMaxLength(20);

            builder.HasIndex(au => au.UserName)
                   .IsUnique();

            builder.Property(au => au.PhoneNumber)
                .HasMaxLength(11);
       
            builder.HasIndex(au => au.RefreshToken);
       
            builder.Property(au => au.IDCardFrontUrl).IsRequired();
       
            builder.Property(au => au.IDCardBackUrl).IsRequired();
           
            builder.Property(au => au.ProfilePhotoUrl).IsRequired();
      
        }
    }
}
