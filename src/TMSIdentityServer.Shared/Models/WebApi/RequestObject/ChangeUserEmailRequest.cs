using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.RequestObject
{
    public class ChangeUserEmailRequest
    {
        [JsonProperty("newEmail")]
        [Required]
        [EmailAddress]
        public string NewEmail { get; set; }
    }
}
