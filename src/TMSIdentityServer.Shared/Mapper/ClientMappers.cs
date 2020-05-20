using IdentityServer4.Models;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Shared.Mapper
{
    public static class ClientMappers
    {
        public static ClientDetailsResponse Map(Client client)
        {
            if (client == null)
                return new ClientDetailsResponse();

            return new ClientDetailsResponse
            {
                Enabled = client.Enabled,
                ClientId = client.ClientId,
                ProtocolType = client.ProtocolType,
                RequireClientSecret = client.RequireClientSecret,
                ClientName = client.ClientName,
                AccessTokenLifetime = client.AccessTokenLifetime,
                AllowedGrantTypes = client.AllowedGrantTypes,
                Claims = client.Claims,
                RedirectUris = client.RedirectUris,
                PostLogoutRedirectUris = client.PostLogoutRedirectUris,
                AllowedCorsOrigins = client.AllowedCorsOrigins,
                AllowedScopes = client.AllowedScopes
            };
        }
    }
}
