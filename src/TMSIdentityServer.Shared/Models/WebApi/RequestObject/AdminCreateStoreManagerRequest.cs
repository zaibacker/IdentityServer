using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.RequestObject
{
    public class AdminCreateStoreManagerRequest
    {
        [JsonProperty("userName")]
        [Required]
        public string UserName { get; set; }

        [JsonProperty("email")]
        [EmailAddress]
        [Required]
        public string Email { get; set; }

        [JsonProperty("password")]
        [RegularExpression(@"^(?=.*\d)(?=.*[a-z])(?!.*\s).{6,100}$")]
        [Required]
        public string Password { get; set; }

        [JsonProperty("storeId")]
        [Required]
        public string StoreId { get; set; }

        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("urlProfile")]
        public string UrlProfile { get; set; }
    }
}