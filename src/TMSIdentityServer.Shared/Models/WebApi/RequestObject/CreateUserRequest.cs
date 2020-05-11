using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.RequestObject
{
    public class CreateUserRequest
    {
        [JsonProperty("userName")]
        [Required]
        public string UserName { get; set; }

        [JsonProperty("email")]
        [EmailAddress]
        [Required]
        public string Email { get; set; }
        
        [JsonProperty("password")]
        [Required]
        public string Password { get; set; }

        [JsonProperty("selectedRole")]
        [Required]
        public string SelectedRole { get; set; }
    }
}