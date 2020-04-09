using System;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.RequestObject
{
    public class UpdateUserInfosRequest
    {
        [JsonProperty("newFirstName")]
        public string GivenName { get; set; }

        [JsonProperty("newLastName")]
        public string FamilyName { get; set; }

        [JsonProperty("newKanaFirstName")]
        public string KanaGivenName { get; set; }

        [JsonProperty("newKanaLastName")]
        public string KanaFamilyName { get; set; }

        [JsonProperty("newPrefecture")]
        public string Prefecture { get; set; }

        [JsonProperty("newCity")]
        public string City { get; set; }

        [JsonProperty("newPhoneNumber")]
        public string PhoneNumber { get; set; }

        [JsonProperty("newGender")]
        public string Gender { get; set; }

        [JsonProperty("newBirthDate")]
        public DateTime? BirthDate { get; set; }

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
