using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.ResponseObject
{
    public class ApiResourceResponse
    {
        [JsonProperty("apiName")]
        public string ApiName { get; set; }

        [JsonProperty("apiDisplayName")]
        public string ApiDisplayName { get; set; }
    }
}
