using System.Collections.Generic;
using IdentityServer4.Extensions;
using Newtonsoft.Json;
using TMSIdentityServer.Shared.Helpers.CustomValidation;

namespace TMSIdentityServer.Shared.Models.WebApi.RequestObject
{
    public class UpdateAuthorizationCodeClientRequest
    {
        [JsonProperty("newClientScopes")]
        public List<string> NewClientScopes { get; set; }

        [JsonProperty("newRedirectUrls")]
        [EnsureAllValueAreUrls]
        public List<string> NewRedirectUrls { get; set; }

        [JsonProperty("newPostLogoutUrls")]
        [EnsureAllValueAreUrls]
        public List<string> NewPostLogoutUrls { get; set; }

        [JsonProperty("newCorsUrls")]
        [EnsureAllValueAreUrls]
        public List<string> NewCorsUrls { get; set; }

        public bool DoRequestContainValues
            => NewClientScopes.IsNullOrEmpty() == false
               || NewRedirectUrls.IsNullOrEmpty() == false
               || NewPostLogoutUrls.IsNullOrEmpty() == false
               || NewCorsUrls.IsNullOrEmpty() == false;
    }
}