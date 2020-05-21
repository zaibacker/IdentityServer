using System.Collections.Generic;
using IdentityModel;
using IdentityServer4.Models;
using TMSIdentityServer.Shared;

namespace TMSIdentityServer.Web.SeedingFiles.SeedingValues
{
    public static class ApiResourcesSeeding
    {
        public static IEnumerable<ApiResource> SeedingList =>
            new List<ApiResource>
            {
                new ApiResource("UserInfosApi", "UserInfosApi")
                {
                    UserClaims = { JwtClaimTypes.Role }
                },
                new ApiResource("EumoCmsApi", "EumoCmsApi")
                {
                    UserClaims = { JwtClaimTypes.Role , CustomJwtClaimTypes.StoreId }
                }
            };
    }
}