using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.RequestObject
{
    public class SearchUserRequest
    {
        [JsonProperty("ValueToSearchOn")]
        [Required]
        public IReadOnlyList<string> SearchValue { get; set; }
    }
}
