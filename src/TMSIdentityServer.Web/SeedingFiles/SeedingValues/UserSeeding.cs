using System.Collections.Generic;
using TMSIdentityServer.Shared.Models.Entities;

namespace TMSIdentityServer.Web.SeedingFiles.SeedingValues
{
    public static class UserSeeding
    {
        public static Dictionary<ApplicationUser, string> UserToSeed
            => new Dictionary<ApplicationUser, string>
            {
                {
                    new ApplicationUser
                    {
                        UserName = "SuperAdmin",
                        NormalizedUserName = "SUPERADMIN",
                        Email = "edward_maire@t-rnd.com",
                        NormalizedEmail = "EDWARD_MAIRE@T-RND.COM",
                        EmailConfirmed = true
                    },
                    "SuperAdmin"
                },
                {
                    new ApplicationUser
                    {
                        UserName = "AdminForToken",
                        NormalizedUserName = "ADMINFORTOKEN",
                        Email = "edward.token@token.token",
                        NormalizedEmail = "EDWARD.TOKEN@TOKEN.TOKEN",
                        EmailConfirmed = true
                    },
                    "Admin"
                }
            };
    }
}