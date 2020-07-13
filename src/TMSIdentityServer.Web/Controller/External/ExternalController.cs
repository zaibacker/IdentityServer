using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using IdentityModel;
using IdentityServer4.Events;
using IdentityServer4.Models;
using IdentityServer4.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.Services.ExternalLogin;
using TMSIdentityServer.Services.UserService;
using TMSIdentityServer.Shared.Models.Entities;
using TMSIdentityServer.Shared.SecurityHeaders;
using TMSIdentityServer.Web.Controller.Account;
using TMSIdentityServer.Web.ViewModels.Error;

namespace TMSIdentityServer.Web.Controller.External
{
    [SecurityHeaders]
    [AllowAnonymous]
    //todo this been tested long time ago need to test it again when the time comes
    public class ExternalController : WebControllerBase<ExternalController>
    {
        private readonly IStringLocalizer<AccountController> _localizer;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IExternalLoginService _externalLoginService;
        private readonly IUserService _userService;
        private readonly IEventService _events;

        public ExternalController(IIdentityServerInteractionService interaction,
            IStringLocalizer<AccountController> localizer,
            SignInManager<ApplicationUser> signInManager,
            IExternalLoginService externalLoginService,
            ILogger<ExternalController> logger,
            IUserService userService,
            IEventService events)
        : base(interaction, logger)
        {
            _externalLoginService = externalLoginService;
            _signInManager = signInManager;
            _userService = userService;
            _localizer = localizer;
            _events = events;
        }

        /// <summary>
        /// initiate roundtrip to external authentication provider
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Challenge(string provider, string returnUrl)
        {
            if (string.IsNullOrEmpty(returnUrl))
                returnUrl = "~/";

            if (Url.IsLocalUrl(returnUrl) == false && _interaction.IsValidReturnUrl(returnUrl) == false)
            {
                _logger.LogWarning($"external Challenge error, url is corrupted: {returnUrl}");
                return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { Error = new ErrorMessage { Error = _localizer["DefaultError"] }, BaseReturnUrl = await GetBaseReturnUrl(returnUrl) });
            }

            var props = new AuthenticationProperties
            {
                RedirectUri = Url.Action(nameof(Callback)),
                Items =
                {
                    {"returnUrl", returnUrl},
                    {"scheme", provider}
                }
            };

            return Challenge(props, provider);
        }

        /// <summary>
        /// Post processing of external authentication
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Callback()
        {
            var result = await HttpContext.AuthenticateAsync(IdentityConstants.ExternalScheme);

            if (result?.Succeeded != true)
            {
                _logger.LogError($"external Callback error: {result?.Failure.Message}");
                return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { Error = new ErrorMessage { Error = _localizer["DefaultError"] } });
            }

            var serviceResult = await _externalLoginService.FindUserFromExternalProvider(result);

            if (serviceResult.IsError)
            {
                _logger.LogError($"external Callback error: {serviceResult.ErrorMessage}");
                return View("~/Views/Shared/Error.cshtml",
                    new ErrorViewModel { Error = new ErrorMessage { Error = _localizer["DefaultError"] } });
            }

            if (serviceResult.Data.User == null)
            {
                //redirect to missing infos page
                var newUser = _externalLoginService.GatherExternalProviderUserInfos(serviceResult.Data.Claims);

                
                if(string.IsNullOrEmpty(newUser.Email))
                    return await GoToErrorPage("User has no email", "メールがありません。");

                return await RegisterNewUserFromExternal(newUser, serviceResult.Data.Claims,
                                   serviceResult.Data.Provider, serviceResult.Data.ProviderUserId, result.Properties.Items["returnUrl"]);
            }

            var additionalLocalClaims = new List<Claim>();
            var localSignInProps = new AuthenticationProperties();

            var loginCallbackResult =
                _externalLoginService.ProcessLoginCallbackForOpenIdConnect(result, additionalLocalClaims,
                    localSignInProps);

            if (loginCallbackResult.IsError)
            {
                _logger.LogError($"external Callback error: {loginCallbackResult.ErrorMessage}");
                return View("~/Views/Shared/Error.cshtml",
                    new ErrorViewModel { Error = new ErrorMessage { Error = _localizer["DefaultError"] } });
            }

            var principal = await _signInManager.CreateUserPrincipalAsync(serviceResult.Data.User);
            additionalLocalClaims.AddRange(principal.Claims);

            var name = principal.FindFirst(JwtClaimTypes.Name)?.Value ?? serviceResult.Data.User.Id;

            await _events.RaiseAsync(new UserLoginSuccessEvent(serviceResult.Data.Provider,
                serviceResult.Data.ProviderUserId, serviceResult.Data.User.Id, name));

            await HttpContext.SignInAsync(serviceResult.Data.User.Id, name, serviceResult.Data.Provider,
                localSignInProps, additionalLocalClaims.ToArray());
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            var logLoginDate = await _userService.RecordLastLoginDate(serviceResult.Data.User);

            if (logLoginDate.IsError)
                _logger.LogInformation($"external callback error: {logLoginDate.ErrorMessage}");

            var returnUrl = result.Properties.Items["returnUrl"];

            if (_interaction.IsValidReturnUrl(returnUrl) || Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return Redirect("~/");
        }

        private async Task<IActionResult> RegisterNewUserFromExternal(ApplicationUser user, IList<Claim> claims, string provider, string providerUserId, string returnUrl)
        {          
            string suffixbase64Guid = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
            var newUserResult = await _externalLoginService.AddNewUserFromExternalProvider(
                 user.UserName,
                 user.Email,
                 claims.SingleOrDefault(c => c.Type == ClaimTypes.GivenName)?.Value,
                 claims.SingleOrDefault(c => c.Type == ClaimTypes.Surname)?.Value,
                 claims.SingleOrDefault(c => c.Type == ClaimTypes.HomePhone)?.Value ?? claims.SingleOrDefault(c => c.Type == ClaimTypes.MobilePhone)?.Value,
                 claims.SingleOrDefault(c => c.Type == ClaimTypes.PostalCode)?.Value,
                 provider,
                 providerUserId);

            /********************* WARNING*******************************/

            var suffix = "";
            //TODO,  it's not a real TODO it's more a WARNING, to prevent 2 users to have the same UserName provided
            //by facebook, a code extension will be added as suffix when creation ONLY if first time failed

            if (newUserResult.IsOk == false)
            {
                suffix = new Random().Next(0, 9999).ToString();

                newUserResult = await _externalLoginService.AddNewUserFromExternalProvider(
                     user.UserName + suffix,
                     user.Email,
                     claims.SingleOrDefault(c => c.Type == ClaimTypes.GivenName)?.Value,
                     claims.SingleOrDefault(c => c.Type == ClaimTypes.Surname)?.Value,
                     claims.SingleOrDefault(c => c.Type == ClaimTypes.HomePhone)?.Value ?? claims.SingleOrDefault(c => c.Type == ClaimTypes.MobilePhone)?.Value,
                     claims.SingleOrDefault(c => c.Type == ClaimTypes.PostalCode)?.Value,
                     provider,
                     providerUserId);

            }

                                    /****************************************************/

            if (newUserResult.IsOk == false)
            {
                _logger.LogError($"External Login Error: {newUserResult.ErrorMessage}");
                return RedirectToAction("ErrorWithCustomMessage", "Home", new { message = _localizer["DefaultError"], baseRedirectUrl = await GetBaseReturnUrl(returnUrl) });
            }

            var getRegisteredUserResult = await _userService.GetUserByName(user.UserName + suffix);

            if (getRegisteredUserResult.IsOk == false)
            {
                _logger.LogError($"External Login Error: {getRegisteredUserResult.ErrorMessage}");
                return RedirectToAction("ErrorWithCustomMessage", "Home", new { message = _localizer["DefaultError"], baseRedirectUrl = await GetBaseReturnUrl(returnUrl) });
            }

            return await LoginAfterAdditionalRegister(provider,providerUserId, returnUrl, getRegisteredUserResult.Data);
        }

        private async Task<IActionResult> LoginAfterAdditionalRegister(string provider, string providerUserId,
            string returnUrl, ApplicationUser user)
        {
            var additionalLocalClaims = new List<Claim>();
            var localSignInProps = new AuthenticationProperties();

            var principal = await _signInManager.CreateUserPrincipalAsync(user);
            additionalLocalClaims.AddRange(principal.Claims);

            var name = principal.FindFirst(JwtClaimTypes.Name)?.Value ?? user.Id;

            await _events.RaiseAsync(new UserLoginSuccessEvent(provider, providerUserId, user.Id, name));

            await HttpContext.SignInAsync(user.Id, name, provider, localSignInProps, additionalLocalClaims.ToArray());
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            var logLoginDate = await _userService.RecordLastLoginDate(user);

            if (logLoginDate.IsError)
                _logger.LogError($"External LoginAfterAdditionalRegister error: {logLoginDate.ErrorMessage}");

            if (_interaction.IsValidReturnUrl(returnUrl) || Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return Redirect("~/");
        }
    }
}