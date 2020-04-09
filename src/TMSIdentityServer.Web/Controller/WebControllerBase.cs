using System.Linq;
using System.Threading.Tasks;
using IdentityServer4.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.Shared;

namespace TMSIdentityServer.Web.Controller
{
    [ApiExplorerSettings(IgnoreApi = true)]
    public abstract class WebControllerBase<T> : Microsoft.AspNetCore.Mvc.Controller where T : class
    {
        // ReSharper disable once InconsistentNaming
        protected readonly IIdentityServerInteractionService _interaction;
        // ReSharper disable once InconsistentNaming
        protected readonly ILogger<T> _logger;

        protected WebControllerBase(IIdentityServerInteractionService interaction,
            ILogger<T> logger)
        {
            _interaction = interaction;
            _logger = logger;
        }

        protected WebControllerBase(ILogger<T> logger)
        {
            _logger = logger;
        }

        protected async Task<string> GetBaseReturnUrl(string returnUrl)
        {
            if (string.IsNullOrEmpty(returnUrl))
                return "~/";

            var context = await _interaction.GetAuthorizationContextAsync(returnUrl);

            return context?.RedirectUri.Split(ConstantValues.OidConnectRedirectUrl).First();
        }

        protected async Task<IActionResult> GoToErrorPage(string errorMessage, string viewErrorMessage, string returnUrl = null)
        {
            _logger.LogError($"An Error happened on the identity server management portal -> error: [{errorMessage}]");
            return RedirectToAction("ErrorWithCustomMessage", "Home", new { message = viewErrorMessage, baseRedirectUrl = await GetBaseReturnUrl(returnUrl) });
        }
    }
}