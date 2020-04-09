using System.Collections.Generic;
using System.Security.Claims;
using TMSIdentityServer.Shared.Models.Entities;

namespace TMSIdentityServer.Shared.Models.Account
{
    public class ExternalLoginResultModel
    {
        public ApplicationUser User { get; set; }

        public string Provider { get; set; }

        public string ProviderUserId { get; set; }

        public IEnumerable<Claim> Claims { get; set; }
    }
}
