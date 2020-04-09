using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.RequestObject
{
    public class RemoveUserFromRolesRequest
    {
        [JsonProperty("rolesToRemoveFrom")]
        [Required]
        public IReadOnlyList<string> RolesToRemoveFrom { get; set; }
    }
}