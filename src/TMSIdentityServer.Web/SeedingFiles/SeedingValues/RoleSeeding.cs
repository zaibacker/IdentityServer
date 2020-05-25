using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace TMSIdentityServer.Web.SeedingFiles.SeedingValues
{
    public static class RoleSeeding
    {
        public static IEnumerable<IdentityRole> SeedingList
            => new List<IdentityRole>
            {
                new IdentityRole("Admin")
                {
                    NormalizedName = "Admin".ToUpper()
                },
                new IdentityRole("Customer")
                {
                    NormalizedName = "Customer".ToUpper()
                },
                new IdentityRole("SuperAdmin")
                {
                    NormalizedName = "SuperAdmin".ToUpper()
                },
                new IdentityRole("StoreManager")
                {
                    NormalizedName = "StoreManager".ToUpper()
                }
            };
    }
}