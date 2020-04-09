using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.RequestObject
{
    public class DeleteApiRequest
    {
        [JsonProperty("apiToDelete")]
        [Required]
        public string ApiToDelete { get; set; }
    }
}