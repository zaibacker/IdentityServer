using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TMSIdentityServer.DataAccess;

namespace TMSIdentityServer.Web.Infra
{
    public static class DatabaseConfig
    {
        public static IServiceCollection ConfigureDatabase(this IServiceCollection services,
            IConfiguration configuration)
        {
            // Config user database Database
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("UserDataBaseConnectionString"),
                    builder =>
                {
                    builder.MigrationsAssembly("TMSIdentityServer.DataAccess");
                    builder.EnableRetryOnFailure(3);
                }));

            // Config mail address Database
            services.AddDbContext<PostalAddressDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("UserDataBaseConnectionString"),
                    builder =>
                    {
                        builder.MigrationsAssembly("TMSIdentityServer.DataAccess");
                        builder.EnableRetryOnFailure(3);
                    }));

            return services;
        }
    }
}