using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.RequestObject
{
    public class CreateRoleRequest
    {
        [JsonProperty("roleToCreate")]
        [Required]
        public string RoleToCreate { get; set; }
    }
}
