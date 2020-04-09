using System.Linq;
using Microsoft.AspNetCore.Identity;

namespace TMSIdentityServer.DataAccess.DbQueries
{
    internal static class RoleQueries
    {
        internal static IQueryable<IdentityRole> GetRoleByName(this IQueryable<IdentityRole> roles, string roleName)
            => roles.Where(r => r.Name == roleName);

        internal static IQueryable<string> GetUserInRoleIdList(this IQueryable<IdentityUserRole<string>> userRoles, string roleId)
            => userRoles.Where(ur => ur.RoleId == roleId)
                .Select(ur => ur.UserId);
    }
}
