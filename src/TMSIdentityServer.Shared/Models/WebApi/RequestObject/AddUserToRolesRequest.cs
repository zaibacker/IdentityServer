using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.RequestObject
{
    public class AddUserToRolesRequest
    {
        [JsonProperty("rolesToAddTo")]
        [Required]
        public IReadOnlyList<string> RolesToAddTo { get; set; }
    }
}