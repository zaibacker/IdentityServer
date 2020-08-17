using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.RequestObject
{
    public class UpdateUserInfosRequest
    {
        [JsonProperty("userName")]
        [RegularExpression(@"[^\s]+",ErrorMessage = "Spaces not allowed.")]
        public string UserName { get; set; }
        
        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("phoneNumber")]
        public string PhoneNumber { get; set; }

        [JsonProperty("urlProfile")]
        public string UrlProfile { get; set; }

        [JsonProperty("pokePayUserId")]
        public string PokePayUserId { get; set; }

        public bool HasAllPropertiesEmpty()
        {
            var type = GetType();
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var hasProperty = properties.Select(x => x.GetValue(this, null))
                .Any(y => y != null && !string.IsNullOrWhiteSpace(y.ToString()));

            return !hasProperty;
        }
    }
}
