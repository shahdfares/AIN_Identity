using AIN.Core.Entities.Identity;
using AIN.Infrastructure.Identity.Configurations;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AIN.Infrastructure.Identity.Contexts
{
    public class AINIdentityDbContext : IdentityDbContext <ApplicationUser> 
    {
        public AINIdentityDbContext(DbContextOptions<AINIdentityDbContext> options) :
            base(options)
        {
             
        }
      
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            builder.ApplyConfiguration(new ApplicationUserConfigurations());


        }
    }
}
