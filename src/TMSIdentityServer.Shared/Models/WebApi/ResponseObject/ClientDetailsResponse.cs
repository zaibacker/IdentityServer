using System.Collections.Generic;
using System.Security.Claims;
using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.ResponseObject
{
    public class ClientDetailsResponse
    {
        [JsonProperty("enabled")]
        public bool Enabled { get; set; }

        [JsonProperty("clientId")]
        public string ClientId { get; set; }

        [JsonProperty("protocolType")]
        public string ProtocolType { get; set; }

        [JsonProperty("requireClientSecret")]
        public bool RequireClientSecret { get; set; }

        [JsonProperty("clientName")]
        public string ClientName { get; set; }

        [JsonProperty("accessTokenLifetime")]
        public int AccessTokenLifetime { get; set; }

        [JsonProperty("allowedGrantTypes")]
        public IEnumerable<string> AllowedGrantTypes { get; set; }

        [JsonProperty("allowedScopes")]
        public IEnumerable<string> AllowedScopes { get; set; }

        [JsonProperty("redirectUris")]
        public IEnumerable<string> RedirectUris { get; set; }

        [JsonProperty("postLogoutRedirectUris")]
        public IEnumerable<string> PostLogoutRedirectUris { get; set; }
        
        [JsonProperty("originCorUrl")]
        public IEnumerable<string> AllowedCorsOrigins { get; set; }
        
        [JsonIgnore]
        public IEnumerable<Claim> Claims { get; set; }
    }
}