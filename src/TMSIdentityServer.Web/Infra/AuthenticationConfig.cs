using System.Security.Claims;
using IdentityModel;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace TMSIdentityServer.Web.Infra
{
    public static class AuthenticationConfig
    {
        public static IServiceCollection ConfigureAuthentication(this IServiceCollection services,
            IConfiguration configuration)
        {
            services.Configure<CookiePolicyOptions>(options =>
            {
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.None;
                options.Secure = CookieSecurePolicy.Always;
            });

            services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.SameSite = SameSiteMode.None;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });

            services.ConfigureExternalCookie(options =>
            {
                options.Cookie.SameSite = SameSiteMode.None;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });

            services.AddAuthentication(options =>
                {
                    options.DefaultScheme = "Cookies";
                    options.DefaultChallengeScheme = "oidc";
                })
                .AddCookie("Cookies", options =>
                {
                    options.Cookie.Name = "Cookies";
                    options.Cookie.SameSite = SameSiteMode.None;
                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                })
                .Services.ConfigureApplicationCookie(options =>
                {
                    options.Cookie.SameSite = SameSiteMode.None;
                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                });

            services.AddAuthentication("Bearer")
                .AddFacebook("Facebook", options =>
                {
                    options.SignInScheme = IdentityConstants.ExternalScheme;
                    options.AppId = configuration.GetSection("FacebookAppCredential").GetSection("AppId").Value;
                    options.AppSecret = configuration.GetSection("FacebookAppCredential").GetSection("AppSecret").Value;

                    //additional claims / scopes
                    options.Scope.Add("user_birthday");
                    options.Scope.Add("user_gender");

                    options.ClaimActions.MapJsonKey(ClaimTypes.DateOfBirth, ClaimTypes.DateOfBirth, ClaimValueTypes.Date);
                })
                .AddIdentityServerAuthentication(options =>
                {
                    options.Authority = configuration.GetSection("EndPoints").GetSection("ApiGetBearerEndPoint").Value;
                    options.RequireHttpsMetadata = false;
                    options.ApiName = "UserInfosApi";
                    options.RoleClaimType = JwtClaimTypes.Role;
                    options.SaveToken = true;
                })
                .Services.ConfigureExternalCookie(options =>
                {
                    options.Cookie.SameSite = SameSiteMode.None;
                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                });

            services.AddAntiforgery(options =>
            {
                options.FormFieldName = "TurdIdentityForgery";
                options.HeaderName = "X-CSRF-TOKEN-TURDIDENTITY";
                options.Cookie.SameSite = SameSiteMode.None;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });

            return services;
        }


        // the day external login become a thing
        /* 
           .AddTwitter("Twitter", options =>
           {
               options.SignInScheme = IdentityConstants.ExternalScheme;
               options.RetrieveUserDetails = true;
               options.ConsumerKey = configuration.GetSection("TwitterAppCredential").GetSection("ConsumerKey").Value;
               options.ConsumerSecret = configuration.GetSection("TwitterAppCredential").GetSection("ConsumerSecret").Value;
           })
           .AddGoogle("Google", options =>
           {
               options.SignInScheme = IdentityConstants.ExternalScheme;
               options.ClientId = configuration.GetSection("GoogleAppCredential").GetSection("ClientId").Value;
               options.ClientSecret = configuration.GetSection("GoogleAppCredential").GetSection("ClientSecret").Value;
           })
        */
    }
}