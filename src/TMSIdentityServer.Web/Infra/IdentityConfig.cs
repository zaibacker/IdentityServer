using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TMSIdentityServer.DataAccess;
using TMSIdentityServer.Services.ProfileService;
using TMSIdentityServer.Shared;
using TMSIdentityServer.Shared.Models.Entities;

namespace TMSIdentityServer.Web.Infra
{
    public static class IdentityConfig
    {
        public static IServiceCollection ConfigureAspIdentity(this IServiceCollection services)
        {
            services.AddIdentity<ApplicationUser, IdentityRole>(options =>
                {
                    options.Password.RequireDigit = true;
                    options.Password.RequiredLength = 6;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Password.RequireUppercase = false;
                    options.Password.RequireLowercase = false;
                    options.User.RequireUniqueEmail = true; 
                    options.User.AllowedUserNameCharacters = SpecialCharacters.Alphabet + SpecialCharacters.SpecialAlphabet+ SpecialCharacters.SpecialNumbers
                                                                                    + SpecialCharacters.SpecialNumbers + SpecialCharacters.Kanji + SpecialCharacters.OtherCharacters
                                                                                    + SpecialCharacters.HiraganaKatakana;
                })
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

            return services;
        }

        /* TODO on azure when move to prod
         * 
              {
                "name": "CertThumb:key",
                "value": "Certificate Thumbprint",
                "slotSetting": false
              },
              {
                "name": "WEBSITE_LOAD_CERTIFICATES",
                "value": "Certificate Thumbprint",
                "slotSetting": false
              },
         */
        private static X509Certificate2 GetCertificateByThumbprint(IConfiguration configuration)
        {
            var store = new X509Store(StoreName.My, StoreLocation.CurrentUser);
            store.Open(OpenFlags.ReadOnly | OpenFlags.OpenExistingOnly);
            var certificateCollection = store.Certificates.Find(X509FindType.FindByThumbprint, configuration["CertThumb:key"], false);

            store.Close();

            foreach (var certificate in certificateCollection)
            {
                if (certificate.Thumbprint == configuration["CertThumb:key"])
                {
                    return certificate;
                }
            }
            throw new CryptographicException("No certificate found");
        }

        private static IIdentityServerBuilder GetCertificate(this IIdentityServerBuilder builder, IConfiguration configuration,
            string wwwRoot, bool isProduction)
        {
            //if (isProduction)
            //{
            //    builder.AddSigningCredential(GetCertificateByThumbprint(configuration));
            //}
            //else
            //{ }
            builder.AddDeveloperSigningCredential(filename: Path.Combine(wwwRoot, "tempkey.rsa"));


            return builder;
        }

        //This should always be called last because it will overwrite some configuration from 
        //basic ASP.net to allow IdentityServer to become the main Authentication authority
        public static IServiceCollection ConfigureIdentityServer(this IServiceCollection services,
            IConfiguration configuration, string wwwRoot, bool isProduction)
        {
            services.AddIdentityServer(options =>
                {
                    options.Events.RaiseErrorEvents = true;
                    options.Events.RaiseInformationEvents = true;
                    options.Events.RaiseFailureEvents = true;
                    options.Events.RaiseSuccessEvents = true;
                })
                .GetCertificate(configuration, wwwRoot, isProduction)
                .AddAspNetIdentity<ApplicationUser>()
                .AddProfileService<CustomProfileService>()
                // this adds the config data from DB (clients, resources)
                .AddConfigurationStore(options =>
                {
                    options.ConfigureDbContext = b =>
                        b.UseSqlServer(configuration.GetConnectionString("ClientDataBaseConnectionString"),
                            sql => sql.MigrationsAssembly("TMSIdentityServer.DataAccess"));
                })
                // this adds the operational data from DB (codes, tokens, consents)
                .AddOperationalStore(options =>
                {
                    options.ConfigureDbContext = b =>
                        b.UseSqlServer(configuration.GetConnectionString("ClientDataBaseConnectionString"),
                            sql => sql.MigrationsAssembly("TMSIdentityServer.DataAccess"));
                });

            return services;
        }
    }
}