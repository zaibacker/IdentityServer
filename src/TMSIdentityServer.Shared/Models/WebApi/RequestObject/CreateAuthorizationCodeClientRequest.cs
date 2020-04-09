using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using IdentityServer4.Extensions;
using Newtonsoft.Json;
using TMSIdentityServer.Shared.Helpers.CustomValidation;

namespace TMSIdentityServer.Shared.Models.WebApi.RequestObject
{
    public class CreateAuthorizationCodeClientRequest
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
        [JsonProperty("redirectUrls")]
        [EnsureAllValueAreUrls]
        public List<string> RedirectUrls { get; set; }

        [Required]
        [JsonProperty("postLogoutUrls")]
        [EnsureAllValueAreUrls]
        public List<string> PostLogoutUrls { get; set; }

        [Required]
        [JsonProperty("corsUrls")]
        [EnsureAllValueAreUrls]
        public List<string> CorsUrls { get; set; }

        public bool DoRequestContainValues
            => ClientScopes.IsNullOrEmpty() == false
               || RedirectUrls.IsNullOrEmpty() == false
               || PostLogoutUrls.IsNullOrEmpty() == false
               || CorsUrls.IsNullOrEmpty() == false;

        [JsonIgnore]
        public string GetClientName
            => ClientName ?? ClientId;
    }
}