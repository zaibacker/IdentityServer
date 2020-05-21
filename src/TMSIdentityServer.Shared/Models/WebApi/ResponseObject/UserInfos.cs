using Newtonsoft.Json;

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
    }
}
