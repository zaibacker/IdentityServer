using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.RequestObject
{
    public class CreateApiRequest
    {
        [JsonProperty("apiNameToCreate")]
        [Required]
        public string ApiNameToCreate { get; set; }

        [JsonProperty("apiDisplayNameToCreate")]
        public string ApiDisplayNameToCreate { get; set; }

        [JsonProperty("desiredRequestedUserClaims")]
        public IEnumerable<string> DesiredRequestedUserClaims { get; set; }

        [JsonIgnore]
        public string GetApiDisplayName
            => ApiDisplayNameToCreate ?? ApiNameToCreate;
    }
}