using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.RequestObject
{
    public class AdminUpdateUserInfosRequest
    {
        [JsonProperty("userName")]
        public string UserName { get; set; }

        [JsonProperty("email")]
        [EmailAddress]
        public string Email { get; set; }

        [JsonProperty("password")]
        [RegularExpression(@"^(?=.*\d)(?=.*[a-z])(?!.*\s).{6,100}$")]
        public string Password { get; set; }

        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("phoneNumber")]
        public string PhoneNumber { get; set; }

        [JsonProperty("storeId")]
        public string StoreId { get; set; }

        [JsonProperty("urlProfile")]
        public string UrlProfile { get; set; }

        [JsonProperty("postalCode")]
        public string PostalCode { get; set; }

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