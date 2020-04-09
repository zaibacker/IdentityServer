using System.Net.Http;
using System.Threading.Tasks;
using IdentityModel.Client;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.Shared.Models.Configurations;

namespace TMSIdentityServer.Services.BearerTokenService
{
    public class BearerTokenService : IBearerTokenService
    {
        private readonly BearerTokenServiceConfig _serviceConfig;
        private readonly ILogger<BearerTokenService> _logger;
        private static readonly HttpClient Client = new HttpClient();

        public BearerTokenService(BearerTokenServiceConfig serviceConfig,
            ILogger<BearerTokenService> logger)
        {
            _serviceConfig = serviceConfig;
            _logger = logger;
        }

        public async Task<ServiceResult<string>> GetClientBaseBearerTokenAsync()
        {
            var disco = await Client.GetDiscoveryDocumentAsync(_serviceConfig.Address);

            if (disco.IsError)
            {
                _logger.LogError($"GetClientBaseBearerTokenAsync, an error happened : [{disco.Error}]");
                return ServiceResult<string>.Error(disco.Error);
            }

            var tokenResponse = await Client.RequestClientCredentialsTokenAsync(new ClientCredentialsTokenRequest
            {
                Address = disco.TokenEndpoint,
                ClientId = _serviceConfig.ClientId,
                ClientSecret = _serviceConfig.ClientSecret,
                Scope = _serviceConfig.Scope
            });

            return ServiceResult<string>.Ok($"Bearer {tokenResponse.AccessToken}");
        }
    }
}
