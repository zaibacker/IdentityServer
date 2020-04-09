using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.RequestObject
{
    public class  UpdateResourceOwnerClientRequest
    {
        [JsonProperty("newClientScopes")]
        [Required]
        public List<string> NewClientScopes { get; set; }

        public bool DoRequestContainValues
            => NewClientScopes.Any();
    }
}

