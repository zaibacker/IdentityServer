using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.RequestObject
{
    public class GetUserEmailListRequest
    {
        [JsonProperty("userIds")]
        [Required]
        public IReadOnlyList<string> UserIds { get; set; }
    }
}