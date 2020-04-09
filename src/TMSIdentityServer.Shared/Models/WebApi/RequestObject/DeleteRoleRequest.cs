using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.RequestObject
{
    public class DeleteRoleRequest
    {
        [JsonProperty("roleToDelete")]
        [Required]
        public string RoleToDelete { get; set; }
    }
}