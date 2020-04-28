using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using TMSIdentityServer.Shared.Models.Account;
using TMSIdentityServer.Shared.Models.Entities;

namespace TMSIdentityServer.Services.ExternalLogin
{
    public interface IExternalLoginService
    {
        Task<ServiceResultNoData> AddNewUserFromExternalProvider(string userName, string email, DateTime birthDate,
            string gender, string provider, string providerUserId);

        Task<ServiceResult<ExternalLoginResultModel>> FindUserFromExternalProvider(AuthenticateResult result);

        (ApplicationUser, IList<Claim>) GatherExternalProviderUserInfos(IEnumerable<Claim> claims);

        ServiceResultNoData ProcessLoginCallbackForOpenIdConnect(AuthenticateResult externalResult,
            IList<Claim> localClaims, AuthenticationProperties localSignInProps);
    }
}