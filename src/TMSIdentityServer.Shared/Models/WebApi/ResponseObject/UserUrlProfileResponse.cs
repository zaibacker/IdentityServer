using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.ResponseObject
{
    public class UserUrlProfileResponse
    {
        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("userUrlProfile")]
        public string UserUrlProfile { get; set; }
    }
}