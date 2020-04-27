using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using TMSIdentityServer.Shared.Models.Configurations;
using TMSIdentityServer.Web.Resources;

namespace TMSIdentityServer.Web.Infra
{
    public static class BasicServerConfig
    {
        public static IServiceCollection AddAppServicesSettings(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<SendGridConfig>(configuration.GetSection("EmailServiceSetting"));
            services.AddSingleton(resolver => resolver.GetRequiredService<IOptions<SendGridConfig>>().Value);

            services.Configure<BearerTokenServiceConfig>(configuration.GetSection("BearerServiceConfig"));
            services.AddSingleton(resolver => resolver.GetRequiredService<IOptions<BearerTokenServiceConfig>>().Value);

            services.Configure<ClientsSettings>(configuration.GetSection("ClientsSettings"));
            services.AddSingleton(resolver => resolver.GetRequiredService<IOptions<ClientsSettings>>().Value);

            services.Configure<PasswordGeneratorConfig>(configuration.GetSection("PasswordGeneratorConfig"));
            services.AddSingleton(resolver => resolver.GetRequiredService<IOptions<PasswordGeneratorConfig>>().Value);
            
            return services;
        }

        public static IServiceCollection ConfigureAppBasicSettings(this IServiceCollection services)
        {
            services.AddRazorPages()
                .SetCompatibilityVersion(CompatibilityVersion.Version_3_0)
                .AddRazorRuntimeCompilation()
                .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
                .AddDataAnnotationsLocalization(options =>
                {
                    var type = typeof(ModelsSharedResources);
                    // ReSharper disable once AssignNullToNotNullAttribute
                    var assemblyName = new AssemblyName(type.GetTypeInfo().Assembly.FullName);
                    var factory = services.BuildServiceProvider().GetService<IStringLocalizerFactory>();
                    var localizer = factory.Create("ModelsSharedResources", assemblyName.Name);
                    options.DataAnnotationLocalizerProvider = (t, f) => localizer;
                })
                .ConfigureApiBehaviorOptions(options =>
                {
                    options.SuppressMapClientErrors = true;
                })
                .AddNewtonsoftJson(options =>
                {
                    options.SerializerSettings.Formatting = Formatting.None;
                    options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
                    options.SerializerSettings.DateTimeZoneHandling = DateTimeZoneHandling.Utc;
                });

            services.AddControllersWithViews()
                .AddNewtonsoftJson(options =>
                {
                    options.SerializerSettings.Formatting = Formatting.None;
                    options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
                    options.SerializerSettings.DateTimeZoneHandling = DateTimeZoneHandling.Utc;
                });

            services.AddLocalization(options => options.ResourcesPath = "Resources");

            return services;
        }

        // ReSharper disable once InconsistentNaming
        public static IServiceCollection IISConfiguration(this IServiceCollection services)
        {
            services.Configure<IISOptions>(iis =>
            {
                iis.AuthenticationDisplayName = "Windows";
                iis.AutomaticAuthentication = false;
            });

            return services;
        }
        
        public static IServiceCollection AddCustomLogging(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddLogging(loggingBuilder =>
            {
                loggingBuilder.AddConfiguration(configuration.GetSection("Logging"));
                loggingBuilder.AddConsole();
                loggingBuilder.AddDebug();
            });

            return services;
        }
    }
}