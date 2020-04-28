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
using TMSIdentityServer.Web.ViewModels.External;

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
                return View("~/Views/Shared/Error.cshtml",  new ErrorViewModel { Error = new ErrorMessage { Error = _localizer["DefaultError"] }, BaseReturnUrl = await GetBaseReturnUrl(returnUrl)});
            }

            // windows authentication needs special handling
            /*if (AccountOptionsModel.WindowsAuthenticationSchemeName == provider)
            {
                return await ProcessWindowsLoginAsync(returnUrl);
            }*/

            var props = new AuthenticationProperties
            {
                RedirectUri = Url.Action(nameof(Callback)),
                Items =
                {
                    {"returnUrl", returnUrl},
                    {"scheme", provider},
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
                return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { Error = new ErrorMessage { Error = _localizer["DefaultError"] }});
            }

            var serviceResult = await _externalLoginService.FindUserFromExternalProvider(result);

            if (serviceResult.IsError)
            {
                _logger.LogError($"external Callback error: {serviceResult.ErrorMessage}");
                return View("~/Views/Shared/Error.cshtml",
                    new ErrorViewModel { Error = new ErrorMessage { Error = _localizer["DefaultError"] }});
            }

            if (serviceResult.Data.User == null)
            {
                //redirect to missing infos page
                var (newUser, newUserClaims) =
                    _externalLoginService.GatherExternalProviderUserInfos(serviceResult.Data.Claims);

                return RegisterAdditionalInfos(newUser, newUserClaims, result.Properties.Items["returnUrl"],
                                   serviceResult.Data.Provider, serviceResult.Data.ProviderUserId);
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
                    new ErrorViewModel { Error = new ErrorMessage { Error = _localizer["DefaultError"] }});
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

        /// <summary>
        ///  display the register view
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult RegisterAdditionalInfos(ApplicationUser user, IList<Claim> claims, string returnUrl, string provider, string providerUserId)
        {
            var birthdayString = claims.SingleOrDefault(c => c.Type == JwtClaimTypes.BirthDate)?.Value;
            var registerViewModel = new RegisterAdditionalInfosViewModel
            {
                ReturnUrl = returnUrl,
                Email = user.Email,
                Birthday = string.IsNullOrEmpty(birthdayString) == true ? new DateTime() : DateTime.Parse(birthdayString),
                Gender = claims.SingleOrDefault(c => c.Type == JwtClaimTypes.Gender)?.Value,
                Username = user.UserName,
                BaseReturnUrl = Url.Action("Login", "Account", new { returnUrl }),
                Provider = provider,
                ProviderUserId = providerUserId
            };

            return View(registerViewModel);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterAdditionalInfos(RegisterAdditionalInfosViewModel model, string returnUrl)
        {
            var newUserResult = await _externalLoginService.AddNewUserFromExternalProvider(model.Username, model.Email, model.Birthday, model.Gender,
                model.Provider, model.ProviderUserId);

            if (newUserResult.IsOk)
            {
                var userLogin = await _userService.GetUserByName(model.Username);

                return await LoginAfterAdditionalRegister(model.Provider, model.ProviderUserId, returnUrl, userLogin.Data);
            }

            _logger.LogError($"Register error: {newUserResult.ErrorMessage}");
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { Error = new ErrorMessage { Error = _localizer["defaultError"]}, BaseReturnUrl = "~/" });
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