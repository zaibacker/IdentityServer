using System.Collections.Generic;
using IdentityServer4.Extensions;
using Newtonsoft.Json;
using TMSIdentityServer.Shared.Helpers.CustomValidation;

namespace TMSIdentityServer.Shared.Models.WebApi.RequestObject
{
    public class UpdateHybridClientRequest
    {
        [JsonProperty("newClientScopes")]
        public List<string> NewClientScopes { get; set; }
        
        [JsonProperty("newRedirectionUrl")]
        [EnsureAllValueAreUrls]
        public List<string> NewRedirectionUrl { get; set; }

        public bool DoRequestContainValues
            => NewClientScopes.IsNullOrEmpty() == false
               || NewRedirectionUrl.IsNullOrEmpty() == false;
    }
}