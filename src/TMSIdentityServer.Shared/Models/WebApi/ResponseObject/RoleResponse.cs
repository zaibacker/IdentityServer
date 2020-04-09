using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.ResponseObject
{
    public class RoleResponse
    {
        [JsonProperty("roleName")]
        public string RoleName { get; }
        
        public RoleResponse(string roleName)
        {
            RoleName = roleName;
        }
    }
}