using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.RequestObject
{
    public class CreateResourceOwnerClientRequest
    {
        [Required]
        [JsonProperty("clientId")]
        public string ClientId { get; set; }

        [JsonProperty("clientName")]
        public string ClientName { get; set; }

        [JsonProperty("clientScopes")]
        [Required]
        public List<string> ClientScopes { get; set; }
        
        [JsonIgnore]
        public bool DoRequestContainValues
            => ClientScopes.Any();

        [JsonIgnore]
        public string GetClientName
            => ClientName ?? ClientId;
    }
}