using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using IdentityServer4.Extensions;
using Newtonsoft.Json;
using TMSIdentityServer.Shared.Helpers.CustomValidation;

namespace TMSIdentityServer.Shared.Models.WebApi.RequestObject
{
    public class CreateHybridClientRequest
    {
        [Required]
        [JsonProperty("clientId")]
        public string ClientId { get; set; }

        [JsonProperty("clientName")]
        public string ClientName { get; set; }

        [Required]
        [JsonProperty("clientScopes")]
        public List<string> ClientScopes { get; set; }

        [Required]
        [JsonProperty("redirectionUrl")]
        [EnsureAllValueAreUrls]
        public List<string> RedirectionUrl { get; set; }

        public bool DoRequestContainValues
            => ClientScopes.IsNullOrEmpty() == false
               || RedirectionUrl.IsNullOrEmpty() == false;

        [JsonIgnore]
        public string GetClientName
            => ClientName ?? ClientId;
    }
}