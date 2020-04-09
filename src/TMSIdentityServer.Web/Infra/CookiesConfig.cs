using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace TMSIdentityServer.Web.Infra
{
    public static class CookiesConfig
    {
        public static IApplicationBuilder ConfigureCookies(this IApplicationBuilder app)
        {
            //configure the cookies policy
            app.UseCookiePolicy(new CookiePolicyOptions
            {
                MinimumSameSitePolicy = SameSiteMode.None,
                Secure = CookieSecurePolicy.Always,
                //As of DEC 2019 safari has am issue that do not recognize SameSiteMode.none
                OnAppendCookie =
                    context =>
                    {
                        context.CookieOptions.SameSite = SameSiteMode.None;
                        context.CookieOptions.Secure = true;
                    },
                OnDeleteCookie =
                    context =>
                    {
                        context.CookieOptions.SameSite = SameSiteMode.None;
                        context.CookieOptions.Secure = true;
                    }
            });

            return app;
        }
    }
}
