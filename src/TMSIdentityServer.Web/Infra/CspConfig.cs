using System.Threading.Tasks;
using Joonasw.AspNetCore.SecurityHeaders;
using Microsoft.AspNetCore.Builder;

namespace TMSIdentityServer.Web.Infra
{
    public static class CspConfig
    {
        public static IApplicationBuilder ConfigureCsp(this IApplicationBuilder app)
        {
            // this is where you configure the content security policy
            // refer to https://github.com/juunas11/aspnetcore-security-headers
            // content policy resource
            // https://developer.mozilla.org/en-US/docs/Web/HTTP/Headers/Content-Security-Policy
            app.UseCsp(csp =>
            {
                csp.ByDefaultAllow
                    .FromSelf()
                    .OnlyOverHttps();

                csp.AllowScripts
                    .FromSelf()
                    .From("https://cdnjs.cloudflare.com")
                    .AddNonce();

                csp.AllowStyles
                    .FromSelf()
                    .From("https://cdnjs.cloudflare.com");

                csp.AllowFraming
                    .FromNowhere();

                csp.AllowImages
                    .FromSelf();

                csp.AllowBaseUri
                    .FromSelf();

                csp.EnableSandbox()
                    .AllowForms()
                    .AllowSameOrigin()
                    .AllowScripts();

                csp.AllowFrames
                    .FromSelf();

#if (!DEBUG)
                csp.SetUpgradeInsecureRequests();
#endif
                csp.OnSendingHeader = context =>
                {
                    context.ShouldNotSend =
                        context.HttpContext.Request.Path.StartsWithSegments("/swagger")
                        || context.HttpContext.Request.Path.StartsWithSegments("/api")
                        || context.HttpContext.Request.Path.StartsWithSegments("/connect");

                    return Task.CompletedTask;
                };
            });

            return app;
        }
    }
}
