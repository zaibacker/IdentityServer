using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TMSIdentityServer.Shared.Models.Entities;

namespace TMSIdentityServer.DataAccess.EntitiesConfig
{
    internal class PrefectureConfig : IEntityTypeConfiguration<Prefecture>
    {
        public void Configure(EntityTypeBuilder<Prefecture> prefecture)
        {
            prefecture.HasIndex(p => new
                {
                    p.PrefectureCode,
                    p.PrefectureName
                })
                .IsUnique();

            prefecture.HasMany(p => p.Cities)
                .WithOne(c => c.Prefecture)
                .HasPrincipalKey(p => p.PrefectureCode)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}