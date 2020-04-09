using Microsoft.Extensions.DependencyInjection;

namespace TMSIdentityServer.Web.Infra
{
    public static class DeviceDetectorConfig
    {
        public static IServiceCollection AddDeviceDetector(this IServiceCollection services)
        {
            services.AddDetectionCore()
                .AddDevice();

            return services;
        }
    }
}
