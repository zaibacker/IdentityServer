using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.ResponseObject
{
    public class UserNameAndIdResponse
    {
        [JsonProperty("internalUserId")]
        public string UserId { get; set; }

        [JsonProperty("userName")]
        public string UserName { get; set; }

        [JsonProperty("userUrlProfile")]
        public string UserUrlProfile { get; set; }
    }
}