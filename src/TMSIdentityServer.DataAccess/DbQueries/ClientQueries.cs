using System.Linq;
using IdentityServer4.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;

namespace TMSIdentityServer.DataAccess.DbQueries
{
    internal static class ClientQueries
    {
        internal static IQueryable<Client> GetClientFullDetailsByClientId(this IQueryable<Client> clients, string clientId)
            => clients.Include(x => x.AllowedGrantTypes)
                .Include(x => x.RedirectUris)
                .Include(x => x.PostLogoutRedirectUris)
                .Include(x => x.AllowedScopes)
                .Include(x => x.Claims)
                .Include(x => x.AllowedCorsOrigins)
                .Where(x => x.ClientId == clientId);

        internal static IQueryable<Client> GetClients(this IQueryable<Client> clients)
            => clients.Include(x => x.AllowedGrantTypes)
                .Include(x => x.RedirectUris)
                .Include(x => x.PostLogoutRedirectUris)
                .Include(x => x.AllowedCorsOrigins)
                .Include(x => x.AllowedScopes)
                .Include(x => x.Claims);

        internal static IQueryable<Client> GetClientByClientId(this IQueryable<Client> clients, string clientId)
            => clients.Where(x => x.ClientId == clientId);
        
        internal static IQueryable<string> GetListOfClientIdUsingScope(this IQueryable<Client> clients, string researchedScope)
            => clients.Where(w => w.AllowedScopes.Any(s => s.Scope == researchedScope))
                .Select(c => c.ClientId);
    }
}
