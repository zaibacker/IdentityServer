using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TMSIdentityServer.Services.CultureService;
using TMSIdentityServer.Shared;

namespace TMSIdentityServer.Web.Infra
{
    public static class CultureProviderConfig
    {
        public static IServiceCollection AddCultureProvider(this IServiceCollection services, IConfiguration configuration)
        {
            var defaultCulture = configuration.GetSection("CultureConfig").GetSection("DefaultCulture").Value;

            services.Configure<RequestLocalizationOptions>(
                options =>
                {
                    var supportedCultures = GlobalSettings.GetSupportedCultureList;

                    options.DefaultRequestCulture = new RequestCulture(culture: defaultCulture, uiCulture: defaultCulture);
                    options.SupportedCultures = supportedCultures;
                    options.SupportedUICultures = supportedCultures;

                    var cultureProviderService = new CultureService();

                    options.RequestCultureProviders.Insert(0, cultureProviderService);
                });

            return services;
        }
    }
}