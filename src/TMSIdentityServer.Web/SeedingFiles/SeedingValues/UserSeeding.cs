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
                        NormalizedUserName = "SuperAdmin".ToUpper(),
                        Email = "SuperAdmin@t-rnd.com",
                        NormalizedEmail = "SuperAdmin@t-rnd.com".ToUpper(),
                        EmailConfirmed = true
                    },
                    "SuperAdmin"
                },
                {
                    new ApplicationUser
                    {
                        UserName = "AdminForToken",
                        NormalizedUserName = "AdminForToken".ToUpper(),
                        Email = "AdminForToken@t-rnd.com",
                        NormalizedEmail = "AdminForToken@t-rnd.com".ToUpper(),
                        EmailConfirmed = true
                    },
                    "Admin"
                }
            };
    }
}