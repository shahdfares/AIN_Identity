using AIN.Core.Entities.Categories;
using AIN.Infrastructure.Identity.Configurations;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace AIN.Infrastructure.Data
{
    public class AINDbContext : DbContext
    {
        public AINDbContext(DbContextOptions<AINDbContext> options)
            : base(options) 
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
         
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly(),
                  t => t != typeof(ApplicationUserConfigurations));
        }

        #region DbSets

        public DbSet<Category> Category { get; set; }
        public DbSet<SubCategory> SubCategory { get; set; }
        public DbSet<CategorySubCategory> CategorySubCategory { get; set; }
        #endregion

    }




}
