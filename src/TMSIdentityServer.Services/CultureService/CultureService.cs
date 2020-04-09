using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;

namespace TMSIdentityServer.Services.CultureService
{
    public class CultureService : RequestCultureProvider
    {
        public override Task<ProviderCultureResult> DetermineProviderCultureResult(HttpContext httpContext)
        {
            if (httpContext == null)
                return NullProviderCultureResult;

            var query = httpContext.Request.Query;
            var exists = query.TryGetValue("ui_locales", out var culture);
            
            if (!exists)
                return NullProviderCultureResult;

            var providerResultCulture = GetCultureParseResult(culture);

            if (!string.IsNullOrEmpty(culture.ToString()))
            {
                var cookie = httpContext.Request.Cookies[CookieRequestCultureProvider.DefaultCookieName];

                var newCookieValue = CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture));

                if (string.IsNullOrEmpty(cookie) || cookie != newCookieValue)
                {
                    httpContext.Response.Cookies.Append(CookieRequestCultureProvider.DefaultCookieName,
                        newCookieValue, new CookieOptions {Expires = DateTimeOffset.UtcNow.AddMonths(3), Secure = true, SameSite = SameSiteMode.None});
                }
            }

            return Task.FromResult(providerResultCulture);
        }

        private static ProviderCultureResult GetCultureParseResult(string cultureName)
        {
            if (string.IsNullOrWhiteSpace(cultureName))
                return null;
            
            return new ProviderCultureResult(cultureName, cultureName);
        }
    }
}