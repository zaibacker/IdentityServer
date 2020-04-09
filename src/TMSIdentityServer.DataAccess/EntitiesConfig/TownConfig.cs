using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TMSIdentityServer.Shared.Models.Entities;

namespace TMSIdentityServer.DataAccess.EntitiesConfig
{
    internal class TownConfig : IEntityTypeConfiguration<Town>
    {
        public void Configure(EntityTypeBuilder<Town> town)
        {
            town.HasIndex(p => p.PostalCode)
                .IsUnique();
        }
    }
}