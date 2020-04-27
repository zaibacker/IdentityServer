using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using IdentityModel;
using IdentityServer4.Extensions;
using IdentityServer4.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.Services.ClientService;
using TMSIdentityServer.Shared;
using TMSIdentityServer.Shared.Models.Account;

namespace TMSIdentityServer.Services.AccountModelBuilderService
{
    public class AccountModelBuilderService : IAccountModelBuilderService
    {
        private readonly string _windowsAuthenticationSchemeName;
        private readonly IIdentityServerInteractionService _interaction;
        private readonly IAuthenticationSchemeProvider _schemeProvider;
        private readonly ILogger<AccountModelBuilderService> _logger;
        private readonly IClientService _clientService;

        public AccountModelBuilderService(IIdentityServerInteractionService interaction,
                                          ILogger<AccountModelBuilderService> logger,
                                          IClientService clientService,
                                          IAuthenticationSchemeProvider schemeProvider)
        {
            _clientService = clientService;
            _schemeProvider = schemeProvider;
            _windowsAuthenticationSchemeName = Microsoft.AspNetCore.Server.IISIntegration.IISDefaults.AuthenticationScheme;
            _logger = logger;
            _interaction = interaction;
        }

        public async Task<LoginModel> BuildLoginModel(string returnUrl)
        {
            var context = await _interaction.GetAuthorizationContextAsync(returnUrl);

            if (context?.IdP != null)
            {
                // this is meant to short circuit the UI and only trigger the one external IdP
                return new LoginModel
                {
                    EnableLocalLogin = false,
                    ReturnUrl = returnUrl,
                    Username = context.LoginHint,
                    ExternalProviders = new[] { new ExternalProvider { AuthenticationScheme = context.IdP } }
                };
            }

            var schemes = await _schemeProvider.GetAllSchemesAsync();
            
            var providers = schemes
                .Where(x => x.DisplayName != null ||
                            (x.Name.Equals(_windowsAuthenticationSchemeName, StringComparison.OrdinalIgnoreCase))
                )
                .Select(x => new ExternalProvider
                {
                    DisplayName = x.DisplayName,
                    AuthenticationScheme = x.Name
                }).ToList();

            var allowLocal = true;

            if (context?.ClientId != null)
            {
                var client = await _clientService.IsClientEnabled(context.ClientId);

                if (client.IsOk)
                {
                    allowLocal = client.Data.EnableLocalLogin;

                    if (client.Data.IdentityProviderRestrictions != null && client.Data.IdentityProviderRestrictions.Any())
                    {
                        providers = providers.Where(provider => client.Data.IdentityProviderRestrictions.Contains(provider.AuthenticationScheme)).ToList();
                    }
                }
                if (client.IsError)
                {
                    _logger.LogError($"BuildLoginModel error: {client.ErrorMessage}");
                }
            }

            return new LoginModel
            {
                RememberLoginAllowed = false,
                EnableLocalLogin = allowLocal && AccountOptionsConstants.AllowLocalLogin,
                ReturnUrl = returnUrl,
                Username = context?.LoginHint,
                ExternalProviders = providers.ToArray()
            };
        }

        public async Task<LoginModel> BuildLoginModel(LoginInputModel model)
        {
            var vm = await BuildLoginModel(model.ReturnUrl);
            vm.Username = model.Username;
            vm.RememberLogin = model.RememberLogin;

            return vm;
        }

        public async Task<LogoutModel> BuildLogoutModel(string logoutId, ClaimsPrincipal user)
        {
            var logoutViewModel = new LogoutModel
            {
                LogoutId = logoutId,
                ShowLogoutPrompt = AccountOptionsConstants.ShowLogoutPrompt
            };

            if (user?.Identity.IsAuthenticated != true)
            {
                // if the user is not authenticated, then just show logged out page
                logoutViewModel.ShowLogoutPrompt = false;
                return logoutViewModel;
            }

            var context = await _interaction.GetLogoutContextAsync(logoutId);

            if (context?.ShowSignoutPrompt == false)
            {
                // it's safe to automatically sign-out
                logoutViewModel.ShowLogoutPrompt = false;
                return logoutViewModel;
            }

            return logoutViewModel;
        }

        public async Task<LoggedOutModel> BuildLoggedOutModel(string logoutId, ClaimsPrincipal user, HttpContext httpContext)
        {
            var logout = await _interaction.GetLogoutContextAsync(logoutId);

            var logoutViewModel = new LoggedOutModel
            {
                AutomaticRedirectAfterSignOut = AccountOptionsConstants.AutomaticRedirectAfterSignOut,
                PostLogoutRedirectUri = logout?.PostLogoutRedirectUri,
                ClientName = string.IsNullOrEmpty(logout?.ClientName) ? logout?.ClientId : logout?.ClientName,
                SignOutIframeUrl = logout?.SignOutIFrameUrl,
                LogoutId = logoutId
            };

            if (user?.Identity.IsAuthenticated == true)
            {
                var idp = user.FindFirst(JwtClaimTypes.IdentityProvider)?.Value;

                if (idp != null && idp != IdentityServer4.IdentityServerConstants.LocalIdentityProvider)
                {
                    var providerSupportSignOut = await httpContext.GetSchemeSupportsSignOutAsync(idp);

                    if (providerSupportSignOut)
                    {
                        if (logoutViewModel.LogoutId == null)
                        {
                            logoutViewModel.LogoutId = await _interaction.CreateLogoutContextAsync();
                        }
                        
                        logoutViewModel.ExternalAuthenticationScheme = idp;
                    }
                }
            }

            return logoutViewModel;
        }
    }
}
