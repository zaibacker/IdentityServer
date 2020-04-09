using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TMSIdentityServer.Shared.Models.Entities;

namespace TMSIdentityServer.DataAccess.EntitiesConfig
{
    internal class CityConfig : IEntityTypeConfiguration<City>
    {
        public void Configure(EntityTypeBuilder<City> city)
        {
            city.HasIndex(p => new
                {
                    p.CityCode,
                    p.CityName
                })
                .IsUnique();

            city.HasMany(p => p.Towns)
                .WithOne(c => c.City)
                .HasPrincipalKey(p => p.CityCode)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}