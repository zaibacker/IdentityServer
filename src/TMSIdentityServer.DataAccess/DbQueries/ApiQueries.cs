using System.Linq;
using System.Runtime.CompilerServices;
using IdentityServer4.EntityFramework.Entities;

[assembly: InternalsVisibleTo("TMSIdentityServer.DataAccess.Test")]
namespace TMSIdentityServer.DataAccess.DbQueries
{
    internal static class ApiQueries
    {
        internal static IQueryable<ApiResource> GetApiByName(this IQueryable<ApiResource> apis, string apiName)
            => apis.Where(a => a.Name == apiName);

        internal static IQueryable<string> GetApiNameList(this IQueryable<ApiResource> apis)
            => apis.Select(x => x.Name);
    }
}
