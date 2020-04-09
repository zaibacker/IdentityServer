using Microsoft.EntityFrameworkCore;
using TMSIdentityServer.DataAccess.EntitiesConfig;
using TMSIdentityServer.Shared.Models.Entities;

namespace TMSIdentityServer.DataAccess
{
    //Package Manager Command to create a new migration
    //Add-Migration <Migration Name> -c PostalAddressDbContext  -Project TMSIdentityServer.DataAccess -StartupProject TMSIdentityServer.Web

    //Package Manager Command to update the db
    //Update-Database -c PostalAddressDbContext

    // ReSharper disable once ClassNeverInstantiated.Global
    public class PostalAddressDbContext : DbContext
    {
        public DbSet<Prefecture> Prefectures { get; set; }

        public DbSet<City> Cities { get; set; }

        public DbSet<Town> Towns { get; set; }

        public PostalAddressDbContext(DbContextOptions<PostalAddressDbContext> options)
            : base(options)
        { }
        
        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Set up the Entities that need extra configuration
            builder.ApplyConfiguration(new PrefectureConfig());
            builder.ApplyConfiguration(new CityConfig());
            builder.ApplyConfiguration(new TownConfig());
        }
    }
}
