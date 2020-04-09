using Microsoft.AspNetCore.Identity;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Shared.Mapper
{
    public static class RoleMapper
    {
        public static Role Map(IdentityRole role)
        {
            return new Role
            {
                Name = role.Name,
                NormalizedName = role.NormalizedName
            };
        }
    }
}
