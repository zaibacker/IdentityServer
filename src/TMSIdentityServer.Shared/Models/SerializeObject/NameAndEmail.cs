using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.SerializeObject
{
    public class NameAndEmail
    {
        [JsonProperty("UserId")]
        public string UserId { get; set; }

        [JsonProperty("Name")]
        public string Name { get; set; }

        [JsonProperty("Email")]
        public string Email { get; set; }
        
        [JsonProperty("IsEmailVerified")]
        public bool IsEmailVerified { get; set; }
    }
}