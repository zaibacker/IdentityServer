using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.ResponseObject
{
    public class UserInfos
    {
        [JsonProperty("internalUserId")]
        public string UserId { get; set; }

        [JsonProperty("logonName")]
        public string UserName { get; set; }
        
        [JsonProperty("givenName")]
        public string GivenName { get; set; }

        [JsonProperty("familyName")]
        public string FamilyName { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("confirmedEmail")]
        public bool ConfirmedEmail { get; set; }

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("prefecture")]
        public string Prefecture { get; set; }
    }
}
