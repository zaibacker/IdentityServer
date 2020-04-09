using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using IdentityModel;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.DataAccess.Repositories.Interfaces;
using TMSIdentityServer.Services.UserService;
using TMSIdentityServer.Shared;
using TMSIdentityServer.Shared.Models.Account;
using TMSIdentityServer.Shared.Models.Entities;

namespace TMSIdentityServer.Services.ExternalLogin
{
    //todo this been tested long time ago need to test it again when the time comes
    public class ExternalLoginService : IExternalLoginService
    {
        private readonly ILogger<ExternalLoginService> _logger;
        private readonly IUserRepository _userRepertory;
        private readonly IUserService _userService;

        public ExternalLoginService(ILogger<ExternalLoginService> logger,
                                    IUserRepository userRepertory,
                                    IUserService userService)
        {
            _userRepertory = userRepertory;
            _userService = userService;
            _logger = logger;
        }

        public async Task<ServiceResult<ExternalLoginResultModel>> FindUserFromExternalProvider(AuthenticateResult result)
        {
            var externalUser = result.Principal;

            var userId = externalUser.FindFirst(JwtClaimTypes.Subject) ?? externalUser.FindFirst(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return ServiceResult<ExternalLoginResultModel>.Error("No userId could be claimed");
            }

            // remove the user id claim so we don't include it as an extra claim if/when we provision the user
            var claims = externalUser.Claims.ToList();
            claims.Remove(userId);

            var provider = result.Properties.Items["scheme"];
            var providerUserId = userId.Value;

            var externalLoginUserSearchResult = await _userRepertory.FindExternalLoginUser(provider, providerUserId);

            if (externalLoginUserSearchResult.IsError)
            {
                _logger.LogError($"FindUserFromExternalProvider, an error happened in FindExternalLoginUser : [{externalLoginUserSearchResult.ErrorMessage}]");
                return ServiceResult<ExternalLoginResultModel>.Error($"error: {externalLoginUserSearchResult.ErrorMessage}, user id: {providerUserId}");
            }

            var resultItems = new ExternalLoginResultModel
            {
                User = externalLoginUserSearchResult.Entity,
                Claims = claims,
                Provider = provider,
                ProviderUserId = providerUserId
            };

            return ServiceResult<ExternalLoginResultModel>.Ok(resultItems);
        }

        public (ApplicationUser, IList<Claim>) GatherExternalProviderUserInfos(IEnumerable<Claim> claims)
        {
            var claimsToAdd = new List<Claim>();
            var enumerable = claims.ToList();

            var userName = enumerable.FirstOrDefault(x => x.Type == JwtClaimTypes.Name)?.Value ??
                       enumerable.FirstOrDefault(x => x.Type == ClaimTypes.Name)?.Value;

            var first = enumerable.FirstOrDefault(x => x.Type == JwtClaimTypes.GivenName)?.Value ??
                        enumerable.FirstOrDefault(x => x.Type == ClaimTypes.GivenName)?.Value;

            var last = enumerable.FirstOrDefault(x => x.Type == JwtClaimTypes.FamilyName)?.Value ??
                       enumerable.FirstOrDefault(x => x.Type == ClaimTypes.Surname)?.Value;

            if (first != null)
            {
                claimsToAdd.Add(new Claim(JwtClaimTypes.GivenName, first));
            }
            if (last != null)
            {
                claimsToAdd.Add(new Claim(JwtClaimTypes.FamilyName, last));
            }

            var email = enumerable.FirstOrDefault(x => x.Type == JwtClaimTypes.Email)?.Value ??
                        enumerable.FirstOrDefault(x => x.Type == ClaimTypes.Email)?.Value;

            var phoneNumber = enumerable.FirstOrDefault(x => x.Type == JwtClaimTypes.PhoneNumber)?.Value ??
                              enumerable.FirstOrDefault(x => x.Type == ClaimTypes.MobilePhone)?.Value;

            var user = new ApplicationUser
            {
                UserName = userName?.Replace(" ", ""),
                Email = email,
                PhoneNumber = phoneNumber
            };

            return (user, claimsToAdd);
        }

        public async Task<ServiceResultNoData> AddNewUserFromExternalProvider(string userName, string email, string phoneNumber,
                                                                              string givenName, string familyName,
                                                                              string provider, string providerUserId)
        {
            var newUserResult = await RegisterNewUser(userName, email, phoneNumber, givenName, familyName);

            if (newUserResult.IsError)
                return ServiceResultNoData.Error(newUserResult.ErrorMessage);

            var userLogin = await _userService.GetUserByName(userName);

            var addLoginResult = await _userRepertory.AddExternalLogin(userLogin.Data, new UserLoginInfo(provider, providerUserId, provider));

            if (addLoginResult.IsError)
            {
                _logger.LogError($"AddNewUserFromExternalProvider, an error happened : [{addLoginResult.ErrorMessage}]");
                return ServiceResultNoData.Error(addLoginResult.ErrorMessage);
            }

            return ServiceResultNoData.Ok();
        }

        public ServiceResultNoData ProcessLoginCallbackForOpenIdConnect(AuthenticateResult externalResult, IList<Claim> localClaims, AuthenticationProperties localSignInProps)
        {
            try
            {
                var sid = externalResult.Principal.Claims.FirstOrDefault(x => x.Type == JwtClaimTypes.SessionId);

                if (sid != null)
                {
                    localClaims.Add(new Claim(JwtClaimTypes.SessionId, sid.Value));
                }

                var idToken = externalResult.Properties.GetTokenValue("id_token");

                if (idToken != null)
                    localSignInProps.StoreTokens(new[] { new AuthenticationToken { Name = "id_token", Value = idToken } });

                return ServiceResultNoData.Ok();
            }
            catch (Exception e)
            {
                _logger.LogError($"ProcessLoginCallbackForOpenIdConnect, an error happened : [{e.Message}]");
                return ServiceResultNoData.Error(e.Message);
            }
        }

        private async Task<ServiceResultNoData> RegisterNewUser(string userName, string email, string phoneNumber,
            string givenName, string familyName)
        {
            var user = new ApplicationUser
            {
                UserName = userName, 
                Email = email,
                PhoneNumber = phoneNumber, 
                GivenName = givenName,
                FamilyName = familyName,
                AcceptedTerms = true,
                IsEnable = true
            };

            var userCreateResult = await _userRepertory.CreateNewUser(user);

            if (userCreateResult.IsError)
            {
                _logger.LogError($"RegisterNewUser(externalLoginService), an error happened : [{userCreateResult.ErrorMessage}]");
                return ServiceResultNoData.Error(userCreateResult.ErrorMessage);
            }

            await _userRepertory.AddUserToRole(user, ConstantValues.CustomerAccount);

            return ServiceResultNoData.Ok();
        }
    }
}
