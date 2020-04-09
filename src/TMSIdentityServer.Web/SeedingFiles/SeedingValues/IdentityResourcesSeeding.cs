using System.Collections.Generic;
using IdentityModel;
using IdentityServer4.Models;
using TMSIdentityServer.Shared;

namespace TMSIdentityServer.Web.SeedingFiles.SeedingValues
{
    public static class IdentityResourcesSeeding
    {
        public static IEnumerable<IdentityResource> SeedingList
            => new List<IdentityResource>
            {
                new IdentityResources.OpenId(),
                new IdentityResources.Profile
                {
                    UserClaims = ClaimToAddToProfileResource
                },
                new IdentityResources.Email
                {
                    Description = "Get your Email details"
                },
                new IdentityResources.Phone
                {
                    Description = "Get your Phone details"
                },
                new IdentityResources.Address
                {
                    Description = "Get your Address details"
                }
            };

        private static ICollection<string> ClaimToAddToProfileResource
            => new List<string>
            {
                JwtClaimTypes.PreferredUserName,
                JwtClaimTypes.Role,
                JwtClaimTypes.BirthDate,
                JwtClaimTypes.Gender,
                JwtClaimTypes.GivenName,
                JwtClaimTypes.FamilyName,
                CustomJwtClaimTypes.KanaGivenName,
                CustomJwtClaimTypes.KanaFamilyName
            };
    }
}