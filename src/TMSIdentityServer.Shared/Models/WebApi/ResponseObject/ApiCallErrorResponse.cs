using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.ResponseObject
{
    public class ApiCallErrorResponse
    {
        [JsonProperty("errorStatus")]
        public int ErrorStatus { get; }

        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; }

        public ApiCallErrorResponse(int errorCode, string errorMessage)
        {
            ErrorMessage = errorMessage;
            ErrorStatus = errorCode;
        }
    }
}
