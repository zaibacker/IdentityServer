using System;
using Joonasw.AspNetCore.SecurityHeaders;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Logging;
using TMSIdentityServer.Web.Infra;
using TMSIdentityServer.Web.SeedingFiles;

namespace TMSIdentityServer.Web
{
    public class Startup
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ILogger<Startup> _logger;

        private IConfiguration Configuration { get; }

        private readonly bool _isSwaggerEnabled;
#if DEBUG
        private readonly bool _isSeedingNeeded;
#endif

        public Startup(IConfiguration configuration,
            IWebHostEnvironment hostingEnvironment,
            ILogger<Startup> logger)
        {
            _hostingEnvironment = hostingEnvironment;
            _logger = logger;
            Configuration = configuration;

            _isSwaggerEnabled = Convert.ToBoolean(Configuration["Swagger:isEnable"]);
#if DEBUG
            _isSeedingNeeded = Convert.ToBoolean(Configuration["seeding:isNeeded"]);
#endif
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddApplicationInsightsTelemetry();

            _logger.LogInformation($"TMSIdentity [START] started at [{DateTime.UtcNow}]");

            _logger.LogInformation($"TMSIdentity [START] started Adding Services at [{DateTime.UtcNow}]");
            
            services.ConfigureDatabase(Configuration)
                .ConfigureAspIdentity()
                .ConfigureAppBasicSettings()
                .AddAppServices()
                .IISConfiguration()
                .ConfigureIdentityServer(Configuration, _hostingEnvironment.WebRootPath, _hostingEnvironment.IsProduction())
                .AddAppServicesSettings(Configuration)
                .AddCustomLogging(Configuration)
                .ConfigureAuthentication(Configuration)
                .AddCultureProvider(Configuration)
                .AddHttpClient()
                .AddDeviceDetector()
                .AddCsp();

            _logger.LogInformation($"TMSIdentity [START] finish Adding Services at [{DateTime.UtcNow}]");

            if (_isSwaggerEnabled)
            {
                _logger.LogInformation($"TMSIdentity [START] started Adding Swagger at [{DateTime.UtcNow}]");

                services.ConfigureSwagger();

                _logger.LogInformation($"TMSIdentity [START] finished Adding Swagger at [{DateTime.UtcNow}]");
            }
        }

        public void Configure(IApplicationBuilder app,
            IWebHostEnvironment env,
            IApiVersionDescriptionProvider apiVersionDescriptionProvider)
        {
            if (env.IsDevelopment())
            {
#if DEBUG
                //Todo only on first db init
                //if seeding:isNeeded is not set in the app settings the default value will be false
                if (_isSeedingNeeded)
                {
                    _logger.LogInformation($"TMSIdentity [START]  seeding at [{DateTime.UtcNow}]");
                    try
                    {
                        Task.WaitAll(DatabaseSeed.SeedingDb(app, env, _logger));
                    }
                    catch (Exception e)
                    {
                        _logger.LogError($"Seeding the db failed with error [{e.Message}]");
                        throw new ApplicationException($"Seeding the db failed with error [{e.Message}]");
                    }
                }
#endif
                app.UseDeveloperExceptionPage();
                IdentityModelEventSource.ShowPII = true;
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
            }

            _logger.LogInformation($"TMSIdentity [START] Environment: [{env.EnvironmentName}]");

            app.ConfigureCsp();

            app.UseHttpsRedirection();
            app.UseDefaultFiles();
            app.UseStaticFiles();

            var options = app.ApplicationServices.GetService<IOptions<RequestLocalizationOptions>>();
            app.UseRequestLocalization(options.Value);

            app.UseIdentityServer();

            app.UseRouting();

            //This should always be AFTER app.UseRouting() and app.UseCors() and BEFORE app.UseEndpoints
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapDefaultControllerRoute();
            });

            app.ConfigureCookies();

            if (_isSwaggerEnabled)
            {
                _logger.LogInformation("TMSIdentity [START] Configuring Swagger");
                app.ConfigureSwagger(apiVersionDescriptionProvider);
            }
        }
    }
}
