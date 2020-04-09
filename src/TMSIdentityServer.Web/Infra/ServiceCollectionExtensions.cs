using IdentityServer4.Services;
using Microsoft.Extensions.DependencyInjection;
using TMSIdentityServer.DataAccess.Repositories;
using TMSIdentityServer.DataAccess.Repositories.Interfaces;
using TMSIdentityServer.Services.AccountModelBuilderService;
using TMSIdentityServer.Services.ApiService;
using TMSIdentityServer.Services.BearerTokenService;
using TMSIdentityServer.Services.ClientService;
using TMSIdentityServer.Services.EmailService;
using TMSIdentityServer.Services.PasswordGenerator;
using TMSIdentityServer.Services.PostalAddressService;
using TMSIdentityServer.Services.ProfileService;
using TMSIdentityServer.Services.RoleService;
using TMSIdentityServer.Services.UserService;

namespace TMSIdentityServer.Web.Infra
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddAppServices(this IServiceCollection services)
        {
            services.AddSingleton<Zxcvbn.Zxcvbn>();

            //repertories
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IApiRepository, ApiRepository>();
            services.AddScoped<IClientRepository, ClientRepository>();
            services.AddScoped<IPostalAddressRepository, PostalAddressRepository>();

            //services
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IApiService, ApiService>();
            services.AddScoped<IClientService, ClientService>();
            services.AddScoped<IPostalAddressService, PostalAddressService>();
            services.AddScoped<IAccountModelBuilderService, AccountModelBuilderService>();
            services.AddScoped<IBearerTokenService, BearerTokenService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IPasswordGeneratorService, PasswordGeneratorService>();
            services.AddTransient<IProfileService, CustomProfileService>();

            return services;
        }
    }
}