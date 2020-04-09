using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IdentityServer4.Events;
using IdentityServer4.Extensions;
using IdentityServer4.Models;
using IdentityServer4.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.Services.AccountModelBuilderService;
using TMSIdentityServer.Services.EmailService;
using TMSIdentityServer.Services.PostalAddressService;
using TMSIdentityServer.Services.UserService;
using TMSIdentityServer.Shared;
using TMSIdentityServer.Shared.Models.Account;
using TMSIdentityServer.Shared.Models.Configurations;
using TMSIdentityServer.Shared.Models.Entities;
using TMSIdentityServer.Shared.SecurityHeaders;
using TMSIdentityServer.Web.ViewModels.Account;
using Wangkanai.Detection;

namespace TMSIdentityServer.Web.Controller.Account
{
    [SecurityHeaders]
    public class AccountController : WebControllerBase<AccountController>
    {
        private readonly IAccountModelBuilderService _accountModelBuilderService;
        private readonly IPostalAddressService _postalAddressService;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly string _resetPasswordTemplateId;
        private readonly string _confirmEmailTemplateId;
        private readonly IEmailService _emailService;
        private readonly IStringLocalizer _localizer;
        private readonly IUserService _userService;
        private readonly IDeviceResolver _detection;
        private readonly IEventService _events;

        public AccountController(IAccountModelBuilderService accountModelBuilderService,
                                IPostalAddressService postalAddressService,
                                IIdentityServerInteractionService interaction,
                                IStringLocalizer<AccountController> localizer,
                                SignInManager<ApplicationUser> signInManager,
                                ILogger<AccountController> logger,
                                IEmailService emailService,
                                IUserService userService,
                                IDeviceResolver detection,
                                SendGridConfig config,
                                IEventService events)
        : base(interaction, logger)
        {
            _signInManager = signInManager;
            _events = events;
            _detection = detection;
            _postalAddressService = postalAddressService;
            _localizer = localizer;
            _accountModelBuilderService = accountModelBuilderService;
            _userService = userService;
            _emailService = emailService;
            _resetPasswordTemplateId = config.ResetPasswordTemplateId;
            _confirmEmailTemplateId = config.ConfirmEmailToken;
        }

        /// <summary>
        /// Show login page
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Login(string returnUrl)
        {
            if (User?.IsAuthenticated() == true)
            {
                return Redirect(string.IsNullOrEmpty(returnUrl) ? "~/" : returnUrl.Replace(ConstantValues.OidConnectRedirectUrl, string.Empty));
            }

            var loginViewModel = await _accountModelBuilderService.BuildLoginModel(returnUrl);

            if (loginViewModel.IsExternalLoginOnly)
            {
                // we only have one option for logging in and it's an external provider (ex: facebook, twitter, google)
                return RedirectToAction("Challenge", "External", new { provider = loginViewModel.ExternalLoginScheme, returnUrl });
            }

            /*
             todo this is in case we need to get a specific / custom parameter from the client
            var context = await _interaction.GetAuthorizationContextAsync(returnUrl);

            var shopId = context?.Parameters[<parameter name>];
            */

            loginViewModel.IsMobileDevice = _detection?.Device?.Type == DeviceType.Mobile;

            loginViewModel.BaseReturnUrl = await GetBaseReturnUrl(returnUrl);

            return View(loginViewModel);
        }

        /// <summary>
        /// Handle post back from username/password login
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginInputModel model, string button)
        {
            if (button != "login")
            {
                var context = await _interaction.GetAuthorizationContextAsync(model.ReturnUrl);

                if (context != null)
                {
                    await _interaction.GrantConsentAsync(context, ConsentResponse.Denied);

                    var tmp = context.RedirectUri.Split(ConstantValues.OidConnectRedirectUrl)[0];

                    if (string.IsNullOrEmpty(tmp) == false)
                        return Redirect(tmp);
                }

                return Redirect("~/");
            }

            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(model.Username, model.Password, model.RememberLogin, lockoutOnFailure: true);

                if (result.Succeeded)
                {
                    var user = await _userService.GetUserByName(model.Username);

                    if (user.IsOk)
                    {
                        await _events.RaiseAsync(new UserLoginSuccessEvent(user.Data.UserName, user.Data.Id, user.Data.UserName));

                        var logLoginDate = await _userService.RecordLastLoginDate(user.Data);

                        if (logLoginDate.IsError)
                            _logger.LogError($"Login error: {logLoginDate.ErrorMessage}");

                        // make sure the returnUrl is still valid, and if so redirect back to authorize endpoint or a local page
                        if (_interaction.IsValidReturnUrl(model.ReturnUrl) || Url.IsLocalUrl(model.ReturnUrl))
                        {
                            return Redirect(model.ReturnUrl);
                        }

                        return Redirect("~/");
                    }
                }
                else if (result.IsLockedOut)
                {
                    ModelState.AddModelError("InvalidCredentials", _localizer["LockedOutErrorMessage"]);
                }
                else
                {
                    await _events.RaiseAsync(new UserLoginFailureEvent(model.Username, "invalid credentials"));
                    ModelState.AddModelError("InvalidCredentials", _localizer["InvalidCredentialsErrorMessage"]);
                }
            }

            // something went wrong, show the login page again with the error message
            var vm = await _accountModelBuilderService.BuildLoginModel(model);

            vm.BaseReturnUrl = await GetBaseReturnUrl(model.ReturnUrl);

            return View(vm);
        }

        /// <summary>
        ///  display the register view
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Register(string returnUrl)
        {
            var registerViewModel = new RegisterViewModel
            {
                ReturnUrl = returnUrl,
                BaseReturnUrl = await GetBaseReturnUrl(returnUrl),
                PrefectureList = await GetAllPrefecture()
            };

            return View(registerViewModel);
        }

        /// <summary>
        /// Registering a new user
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model, string returnUrl)
        {
            model.ReturnUrl = returnUrl;

            if (ModelState.IsValid)
            {
                var newUserResult = await _userService.RegisterNewUser(model.Username, model.Email, model.PhoneNumber,
                                                                       model.Password, model.GivenName, model.FamilyName,
                                                                       model.Prefecture, model.City);
                if (newUserResult.IsOk)
                {
                    var userLogin = await _userService.GetUserByName(model.Username);

                    if (userLogin.IsError)
                        return await GoToErrorPage(userLogin.ErrorMessage, _localizer["DefaultError"], returnUrl);

                    var emailToken = await _userService.GetEmailVerificationToken(userLogin.Data);

                    if (emailToken.IsError)
                        return await GoToErrorPage(emailToken.ErrorMessage, _localizer["DefaultError"], returnUrl);

                    var callbackUrl = Url.Action("ConfirmEmail", "Account", new { userId = userLogin.Data.Id, token = emailToken.Data }, HttpContext.Request.Scheme);

                    var emailResult = await _emailService.SendEmailAsync(userLogin.Data.Email,
                        userLogin.Data.UserName, _confirmEmailTemplateId, callbackUrl);

                    if (emailResult.IsError)
                        return await GoToErrorPage(emailResult.ErrorMessage, _localizer["DefaultError"], returnUrl);

                    if (_interaction.IsValidReturnUrl(model.ReturnUrl) || Url.IsLocalUrl(model.ReturnUrl))
                    {
                        var resultLogin = await _signInManager.PasswordSignInAsync(model.Username, model.Password, false, lockoutOnFailure: true);

                        if (resultLogin.Succeeded)
                        {
                            await _events.RaiseAsync(new UserLoginSuccessEvent(userLogin.Data.UserName, userLogin.Data.Id, userLogin.Data.UserName));

                            var logLoginDate = await _userService.RecordLastLoginDate(userLogin.Data);

                            if (logLoginDate.IsError)
                                _logger.LogError($"register error: {logLoginDate.ErrorMessage}");

                            return Redirect(model.ReturnUrl);
                        }
                    }

                    return Redirect("~/");
                }

                return await GoToErrorPage(newUserResult.ErrorMessage, _localizer["DefaultError"], returnUrl);
            }

            model.BaseReturnUrl = await GetBaseReturnUrl(returnUrl);

            return View(model);
        }

        /// <summary>
        /// Show logout page
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Logout(string logoutId)
        {
            var logoutViewModel = await _accountModelBuilderService.BuildLogoutModel(logoutId, User);

            var getLoutModel = await _interaction.GetLogoutContextAsync(logoutId);

            logoutViewModel.ReturnUrl = getLoutModel?.PostLogoutRedirectUri;

            if (logoutViewModel.ShowLogoutPrompt == false)
            {
                // if the request for logout was properly authenticated from IdentityServer, then
                // we don't need to show the prompt and can just log the user out directly.
                return await Logout(logoutViewModel);
            }

            return View(logoutViewModel);
        }

        /// <summary>
        /// Handle logout page post-back
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout(LogoutInputModel model)
        {
            var logoutViewModel = await _accountModelBuilderService.BuildLoggedOutModel(model.LogoutId, User, HttpContext);

            if (User?.Identity.IsAuthenticated == true)
            {
                await HttpContext.SignOutAsync();
                await _signInManager.SignOutAsync();

                await _events.RaiseAsync(new UserLogoutSuccessEvent(User.GetSubjectId(), User.GetDisplayName()));
            }

            if (logoutViewModel.TriggerExternalSignOut)
                return SignOut(new AuthenticationProperties { RedirectUri = Url.Action("Logout", new { logoutId = logoutViewModel.LogoutId }) }, logoutViewModel.ExternalAuthenticationScheme);

            return View("LoggedOut", logoutViewModel);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword(string returnUrl)
        {
            var forgotPasswordViewModel = new ForgotPasswordViewModel
            {
                ReturnUrl = returnUrl,
                IsEmailCorrect = true,
                BaseReturnUrl = await GetBaseReturnUrl(returnUrl)
            };
            
            return View(forgotPasswordViewModel);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model, string returnUrl)
        {
            model.ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
                return View(model);

            model.IsEmailCorrect = true;

            var user = await _userService.GetUserByEmail(model.Email);

            if (user.IsNotFound)
            {
                model.IsEmailCorrect = false;
                return View(model);
            }
            else if (user.IsError)
            {
                return await GoToErrorPage($"ForgotPassword, GetUserByEmail error: {user.ErrorMessage}", _localizer["DefaultError"], returnUrl);
            }

            var code = await _userService.GetResetPasswordCode(user.Data);

            if (code.IsError)
            {
                return await GoToErrorPage($"ForgotPassword reset password code error: {code.ErrorMessage}", _localizer["DefaultError"], returnUrl);
            }

            var callbackUrl = Url.Action("ResetPassword", "Account", new { userId = user.Data.Id, code = code.Data }, HttpContext.Request.Scheme);

            var emailResult = await _emailService.SendEmailAsync(user.Data.Email, user.Data.UserName, _resetPasswordTemplateId, callbackUrl);

            if (emailResult.IsError)
            {
                return await GoToErrorPage($"ForgotPassword: Email send grid error {emailResult.ErrorMessage}", _localizer["DefaultError"], returnUrl);
            }

            model.BaseReturnUrl = await GetBaseReturnUrl(returnUrl);

            return View("ForgotPasswordConfirmation", model);
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("Account/ResetPassword/{userId}")]
        public async Task<IActionResult> ResetPassword([FromRoute] string userId, string code)
        {
            var user = await _userService.GetUserById(userId);

            if (user.IsNotFound || user.IsError)
            {
                _logger.LogError($"ResetPassword error: {user.ErrorMessage}, with the userid: {userId}");
            }

            var model = new ResetPasswordViewModel { UserId = userId, Code = code };

            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                if (model.Code == null || model.UserId == null)
                {
                    _logger.LogError($"ResetPassword: error Code and/or userId is/are null userId: {model.UserId}, Code: {model.Code}");
                    return RedirectToAction("ErrorWithCustomMessage", "Home", new { message = _localizer["DefaultError"] });
                }

                return View(model);
            }

            var user = await _userService.GetUserById(model.UserId);

            if (user.IsError || user.IsNotFound)
            {
                if (!user.IsError)
                    return RedirectToAction(nameof(ResetPassword), "Account");

                _logger.LogError($"ResetPassword: getUserById returned an error: {user.ErrorMessage}");
                return RedirectToAction("ErrorWithCustomMessage", "Home", new { message = _localizer["DefaultError"] });
            }

            var result = await _userService.ResetUserPassword(user.Data, model.Code, model.Password);

            if (result.IsOk)
            {
                return RedirectToAction(nameof(ResetPasswordConfirmation), "Account");
            }

            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("Account/ConfirmEmail/{userId}")]
        public async Task<IActionResult> ConfirmEmail([FromRoute] string userId, string token)
        {
            var user = await _userService.ConfirmUserEmail(userId, token);

            if (user.IsError)
            {
                if (user.ErrorMessage.Contains("Invalid token"))
                {
                    _logger.LogWarning($"ConfirmEmail error: {user.ErrorMessage}, with the userid: {userId}");
                    return RedirectToAction("ErrorWithCustomMessage", "Home", new { message = _localizer["ExpiredConfirmationEmailError"] });
                }

                _logger.LogError($"ConfirmEmail error: {user.ErrorMessage}, with the userid: {userId}");

                return RedirectToAction("ErrorWithCustomMessage", "Home", new { message = _localizer["DefaultError"] });
            }

            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        private async Task<IReadOnlyList<SelectListItem>> GetAllPrefecture()
        {
            var allPrefectureResult = await _postalAddressService.GetAllPrefecture();

            if (allPrefectureResult.IsOk == false)
            {
                _logger.LogError($"GetAllPrefecture error: {allPrefectureResult.ErrorMessage}");
                throw new ApplicationException();
            }

            var allPrefecture = allPrefectureResult.Data.Select(prefecture => new SelectListItem
            {
                Text = prefecture.Name,
                Value = prefecture.Name,
                Selected = false
            }).ToList();

            allPrefecture.Insert(0, new SelectListItem(_localizer["SelectOneMsg"], ""));
            allPrefecture.Insert(allPrefecture.Count, new SelectListItem(_localizer["OtherMsg"], "その他"));

            return allPrefecture;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> GetCityByPrefecture(string prefecture)
        {
            var allCityForPrefectureResult = await _postalAddressService.GetCityPerPrefecture(prefecture);

            if (allCityForPrefectureResult.IsOk == false)
            {
                _logger.LogError($"GetCityByPrefecture error: {allCityForPrefectureResult.ErrorMessage}, with the prefecture: {prefecture}");
                return RedirectToAction("ErrorWithCustomMessage", "Home", new { message = _localizer["DefaultError"] });
            }

            var cityList = allCityForPrefectureResult.Data.Select(city => new SelectListItem
            {
                Text = city.Name,
                Value = city.Name,
                Selected = false
            }).ToList();

            cityList.Insert(0, new SelectListItem(_localizer["SelectOneMsg"], ""));

            return Json(cityList);
        }

    }
}