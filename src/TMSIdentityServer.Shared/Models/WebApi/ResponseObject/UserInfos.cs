using Newtonsoft.Json;
using System;

namespace TMSIdentityServer.Shared.Models.WebApi.ResponseObject
{
    public class UserInfos
    {
        [JsonProperty("internalUserId")]
        public string UserId { get; set; }

        [JsonProperty("userName")]
        public string UserName { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("confirmedEmail")]
        public bool ConfirmedEmail { get; set; }

        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("pokePayStoreId")]
        public string StoreId { get; set; }

        [JsonProperty("postalCode")]
        public string PostalCode { get; set; }

        [JsonProperty("phoneNumber")]
        public string PhoneNumber { get; set; }

        [JsonProperty("registrationDate")]
        public DateTime RegistrationDate { get; set; }

        [JsonProperty("isEnable")]
        public bool IsEnable { get; set; }

        [JsonProperty("urlProfile")]
        public string UrlProfile { get; set; }

        [JsonProperty("pokePayUserId")]
        public string PokePayUserId { get; set; }
    }
}
