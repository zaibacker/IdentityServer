using System;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.RequestObject
{
    public class UpdateUserInfosRequest
    {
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
