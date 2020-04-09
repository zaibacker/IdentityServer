using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TMSIdentityServer.DataAccess.EntitiesConfig;
using TMSIdentityServer.Shared.Models.Entities;
using TMSIdentityServer.Shared.Models.StoredProcessResult;

namespace TMSIdentityServer.DataAccess
{
    //Package Manager Command to create a new migration
    //Add-Migration <Migration Name> -c ApplicationDbContext  -Project TMSIdentityServer.DataAccess -StartupProject TMSIdentityServer.Web

    //Package Manager Command to update the db
    //Update-Database -c ApplicationDbContext

    // ReSharper disable once ClassNeverInstantiated.Global
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ReSharper disable once RedundantOverriddenMember
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Customize the ASP.NET Identity model and override the defaults if needed.
            // For example, you can rename the ASP.NET Identity table names and more.
            // Add your customizations after calling base.OnModelCreating(builder);

            builder.ApplyConfiguration(new ApplicationUserConfig());

            builder.Entity<SearchUserResult>().HasNoKey();
        }
    }
}
