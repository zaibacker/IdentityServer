using System;
using System.Collections.Generic;
using System.Globalization;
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

        public ApplicationUser GatherExternalProviderUserInfos(IEnumerable<Claim> claims)
        {
            var enumerableToList = claims.ToList();

            var userName = enumerableToList.FirstOrDefault(x => x.Type == ClaimTypes.Name)?.Value;
            
            var email = enumerableToList.FirstOrDefault(x => x.Type == ClaimTypes.Email)?.Value;

            var user = new ApplicationUser
            {
                UserName = userName?.Replace(" ", ""),
                Email = email
            };

            return user;
        }

        public async Task<ServiceResultNoData> AddNewUserFromExternalProvider(string userName,
            string email,
            string firstName,
            string lastName,
            DateTime birthDate,
            string postalCode,
            string provider,
            string providerUserId)
        {
            var newUserResult = await RegisterNewUser(userName, email, firstName, lastName, birthDate, postalCode);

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

        private async Task<ServiceResultNoData> RegisterNewUser(string userName,
            string email,
            string firstName,
            string lastName,
            DateTime birthDate,
            string postalCode)
        {
            var user = new ApplicationUser
            {
                UserName = userName,
                NormalizedUserName = userName.ToUpper(),
                Email = email,
                NormalizedEmail = email.ToUpper(),
                BirthDate = birthDate,
                PostalCode = postalCode,
                FirstName = firstName,
                LastName = lastName,
                AcceptedTerms = true,
                IsEnable = true
            };

            var userCreateResult = await _userRepertory.CreateNewUser(user);

            if (userCreateResult.IsError)
            {
                _logger.LogError(
                    $"RegisterNewUser, an error happened in CreateNewUser : [{userCreateResult.ErrorMessage}]");
                return ServiceResultNoData.Error(userCreateResult.ErrorMessage);
            }

            var roleResult = await _userRepertory.AddUserToRole(user, ConstantValues.CustomerAccount);

            if (roleResult.IsError)
            {
                _logger.LogError($"RegisterNewUser, an error happened in AddUserToRole : [{roleResult.ErrorMessage}]");
                return ServiceResultNoData.Error(roleResult.ErrorMessage);
            }

            var addBirthDateClaimResult = await _userRepertory.AddOrUpdateClaimToUser(user, new Claim(JwtClaimTypes.BirthDate, birthDate.ToString(CultureInfo.InvariantCulture), ClaimValueTypes.Date));

            if (addBirthDateClaimResult.IsError)
            {
                _logger.LogError($"RegisterNewUser, an error happened in AddOrUpdateClaimToUser : [{addBirthDateClaimResult.ErrorMessage}]");
                return ServiceResultNoData.Error(addBirthDateClaimResult.ErrorMessage);
            }

            if (string.IsNullOrEmpty(firstName) == false)
            {
                var addClaimResult = await _userRepertory.AddOrUpdateClaimToUser(user, new Claim(JwtClaimTypes.GivenName, firstName));

                if (addClaimResult.IsError)
                {
                    _logger.LogError($"RegisterNewUser, an error happened in AddOrUpdateClaimToUser : [{addClaimResult.ErrorMessage}]");
                    return ServiceResultNoData.Error(addClaimResult.ErrorMessage);
                }
            }

            if (string.IsNullOrEmpty(lastName) == false)
            {
                var addClaimResult = await _userRepertory.AddOrUpdateClaimToUser(user, new Claim(JwtClaimTypes.FamilyName, lastName));

                if (addClaimResult.IsError)
                {
                    _logger.LogError($"RegisterNewUser, an error happened in AddOrUpdateClaimToUser : [{addClaimResult.ErrorMessage}]");
                    return ServiceResultNoData.Error(addClaimResult.ErrorMessage);
                }
            }

            if (string.IsNullOrEmpty(postalCode) == false)
            {
                var addClaimResult = await _userRepertory.AddOrUpdateClaimToUser(user, new Claim(JwtClaimTypes.Gender, postalCode));

                if (addClaimResult.IsError)
                {
                    _logger.LogError($"RegisterNewUser, an error happened in AddOrUpdateClaimToUser : [{addClaimResult.ErrorMessage}]");
                    return ServiceResultNoData.Error(addClaimResult.ErrorMessage);
                }
            }

            return ServiceResultNoData.Ok();
        }
    }
}
