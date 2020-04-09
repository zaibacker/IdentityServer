using System;
using System.Threading.Tasks;
using IdentityServer4.Models;
using IdentityServer4.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.Shared.SecurityHeaders;
using TMSIdentityServer.Web.ViewModels.Error;

namespace TMSIdentityServer.Web.Controller.Home
{
    [SecurityHeaders]
    public class HomeController : WebControllerBase<HomeController>
    {
        private readonly IStringLocalizer _localizer;

        public HomeController(IIdentityServerInteractionService interaction,
            ILogger<HomeController> logger,
            IStringLocalizer<HomeController> localizer)
        : base(interaction, logger)
        {
            _localizer = localizer;
        }

        public IActionResult Index()
            => View();

        [HttpGet]
        public IActionResult LayoutRedirect(string url)
        {
            if (string.IsNullOrEmpty(url) == false)
            {
                return Redirect(url);
            }

            return Redirect("~/");
        }

        /// <summary>
        /// Shows the error page with a custom message inside
        /// </summary>
        public IActionResult ErrorWithCustomMessage(string message, string baseRedirectUrl)
        {
            var modelToReturn = new ErrorViewModel
                {
                    Error = new ErrorMessage { Error = string.IsNullOrEmpty(message) ? _localizer["DefaultErrorMessage"] : message },
                    BaseReturnUrl = baseRedirectUrl
                };

            return View("Error", modelToReturn);
        }

        /// <summary>
        /// Shows the error page
        /// </summary>
        public async Task<IActionResult> Error(string errorId)
        {
            var vm = new ErrorViewModel();

            // retrieve error details from identity server
            var message = await _interaction.GetErrorContextAsync(errorId);

            if (message != null)
            {
                vm.Error = message;

                _logger.LogWarning(message.ErrorDescription);
            }

            return View("Error", vm);
        }

        [HttpPost]
        public IActionResult SetLanguage(string culture, string returnUrl)
        {
            Response.Cookies.Append(CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddMonths(3), Secure = true, SameSite = SameSiteMode.None }
            );

            return Redirect(returnUrl);
        }
    }
}