using System.Collections.Generic;
using Newtonsoft.Json;
using TMSIdentityServer.Shared.Models.SerializeObject;

namespace TMSIdentityServer.Shared.Models.WebApi.ResponseObject
{
    public class EmailQueryResponse
    {
        [JsonProperty("results")]
        public IList<NameAndEmail> Results { get; set; }
    }
}
