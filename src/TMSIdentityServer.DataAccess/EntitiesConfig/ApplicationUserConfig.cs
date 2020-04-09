using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TMSIdentityServer.Shared.Models.Entities;
// ReSharper disable StringLiteralTypo

namespace TMSIdentityServer.DataAccess.EntitiesConfig
{
    internal class ApplicationUserConfig : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> users)
        {
            users.Property(f => f.IsEnable)
                .HasDefaultValue(true);

            users.Property(f => f.BirthDate)
                .HasColumnType("date");

            users.Property(f => f.RegistrationDate)
                .HasColumnType("smalldatetime")
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("GETUTCDATE()");

            users.Property(f => f.LastUpdateDate)
                .HasColumnType("smalldatetime")
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("GETUTCDATE()");

            users.Property(f => f.LastLoginDate)
                .HasColumnType("smalldatetime");
        }
    }
}
