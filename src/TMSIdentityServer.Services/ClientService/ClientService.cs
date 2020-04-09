using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using IdentityServer4;
using IdentityServer4.Models;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.DataAccess.Repositories.Interfaces;
using TMSIdentityServer.Services.PasswordGenerator;
using TMSIdentityServer.Shared;
using TMSIdentityServer.Shared.Mapper;
using TMSIdentityServer.Shared.Models.Configurations;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;
using ClientMapper = IdentityServer4.EntityFramework.Mappers.ClientMappers;

namespace TMSIdentityServer.Services.ClientService
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _clientRepertory;
        private readonly ClientsSettings _clientsSettings;
        private readonly IPasswordGeneratorService _passwordGeneratorService;
        private readonly ILogger<ClientService> _logger;

        public ClientService(IClientRepository clientRepertory,
            ClientsSettings clientsSettings,
            IPasswordGeneratorService passwordGeneratorService,
            ILogger<ClientService> logger)
        {
            _clientRepertory = clientRepertory;
            _clientsSettings = clientsSettings;
            _passwordGeneratorService = passwordGeneratorService;
            _logger = logger;
        }

        public async Task<ServiceResult<IEnumerable<ClientDetailsResponse>>> GetClientList(CancellationToken ct)
        {
            var getClientListResult = await _clientRepertory.GetClientList(ct);

            if (getClientListResult.IsError)
                _logger.LogError($"GetClientList, an error happened : [{getClientListResult.ErrorMessage}]");

            return ServiceResult<IEnumerable<ClientDetailsResponse>>.FromRepositoryActionResult(getClientListResult,
                () => getClientListResult.Entity.Select(ClientMappers.Map).ToList());
        }

        public async Task<ServiceResult<ClientDetailsResponse>> GetClientById(string clientId, CancellationToken ct)
        {
            var getClientByIdResult = await _clientRepertory.GetClientById(clientId, ct);

            if (getClientByIdResult.IsError)
                _logger.LogError($"GetClientById, an error happened : [{getClientByIdResult.ErrorMessage}]");

            return ServiceResult<ClientDetailsResponse>.FromRepositoryActionResult(getClientByIdResult,
                () => ClientMappers.Map(getClientByIdResult.Entity));
        }

        public async Task<ServiceResultNoData> DeleteClientByClientId(string clientId, CancellationToken ct)
        {
            var deleteClientResult = await _clientRepertory.DeleteClient(clientId, ct);

            if (deleteClientResult.IsError)
                _logger.LogError($"DeleteClientByClientId, an error happened : [{deleteClientResult.ErrorMessage}]");

            return ServiceResultNoData.FromRepositoryActionResult(deleteClientResult);
        }

        public async Task<ServiceResult<string>> CreateHybridClient(string clientId,
            string clientName,
            IEnumerable<string> clientsApi,
            IEnumerable<string> redirectUrls,
            CancellationToken ct)
        {
            var getClientById = await _clientRepertory.GetClientById(clientId, ct);

            if (getClientById.IsError)
            {
                _logger.LogError($"CreateHybridClient, an error happened in GetClientById : [{getClientById.ErrorMessage}]");
                return ServiceResult<string>.Error(getClientById.ErrorMessage);
            }
            else if (getClientById.IsOk)
            {
                _logger.LogWarning($"CreateHybridClient, tried to create a client with an already existing Id : [{clientId}]");
                return ServiceResult<string>.Conflict($"The client with id : [{clientId}] already exist");
            }

            var generateSecretResult = _passwordGeneratorService.GeneratePassword();

            if (generateSecretResult.IsError)
            {
                _logger.LogError($"CreateHybridClient, an error happened in GeneratePassword : [{generateSecretResult.ErrorMessage}]");
                return ServiceResult<string>.Error(generateSecretResult.ErrorMessage);
            }

            var clientToAdd = new Client
            {
                ClientId = clientId,
                ClientName = clientName,
                AllowedGrantTypes = GrantTypes.HybridAndClientCredentials,
                RequireConsent = false,
                AccessTokenLifetime = _clientsSettings.ClientExpireToken,
                ClientSecrets = { new Secret(generateSecretResult.Data.Sha256()) },
                AllowedScopes =
                {
                    IdentityServerConstants.StandardScopes.OpenId,
                    IdentityServerConstants.StandardScopes.Profile,
                    IdentityServerConstants.StandardScopes.Email,
                    IdentityServerConstants.StandardScopes.Phone,
                    IdentityServerConstants.StandardScopes.Address
                },
                UpdateAccessTokenClaimsOnRefresh = true,
                AllowOfflineAccess = true,
                Claims = new List<Claim> { new Claim("ClientType", CustomJwtClaimTypes.HybridClient) }
            };

            foreach (var url in redirectUrls)
            {
                clientToAdd.RedirectUris.Add(url.TrimEnd('/') + ConstantValues.OidConnectRedirectUrl);
                clientToAdd.PostLogoutRedirectUris.Add(url.TrimEnd('/') + ConstantValues.OidConnectPostLogoutUrl);
            }

            foreach (var scope in clientsApi)
            {
                clientToAdd.AllowedScopes.Add(scope);
            }

            var createClientResult = await _clientRepertory.CreateClient(ClientMapper.ToEntity(clientToAdd));

            if (createClientResult.IsOk)
                return ServiceResult<string>.Ok(generateSecretResult.Data);

            _logger.LogError($"CreateHybridClient, an error happened in CreateClient : [{createClientResult.ErrorMessage}], for client  Id : [{clientId}]");
            return ServiceResult<string>.Error(createClientResult.ErrorMessage);
        }

        public async Task<ServiceResult<ClientDetailsResponse>> UpdateHybridClient(string clientId,
            IReadOnlyList<string> newClientScope,
            IReadOnlyList<string> newRedirectUrls,
            CancellationToken ct)
        {
            var getClientById = await _clientRepertory.GetClientById(clientId, ct);

            if (getClientById.IsError)
            {
                _logger.LogError($"CreateHybridClient, an error happened in GetClientById : [{getClientById.ErrorMessage}]");
                return ServiceResult<ClientDetailsResponse>.Error(getClientById.ErrorMessage);
            }
            else if (getClientById.IsNotFound)
            {
                _logger.LogWarning($"CreateHybridClient, tried to update a client that does not exist with Id : [{clientId}]");
                return ServiceResult<ClientDetailsResponse>.NotFound($"The client with id : [{clientId}] cannot be found");
            }

            if (newRedirectUrls?.Any() == true)
            {
                getClientById.Entity.RedirectUris.Clear();
                getClientById.Entity.PostLogoutRedirectUris.Clear();

                foreach (var url in newRedirectUrls)
                {
                    getClientById.Entity.RedirectUris.Add(url.TrimEnd('/') + ConstantValues.OidConnectRedirectUrl);
                    getClientById.Entity.PostLogoutRedirectUris.Add(url.TrimEnd('/') + ConstantValues.OidConnectPostLogoutUrl);
                }
            }

            if (newClientScope?.Any() == true)
            {
                getClientById.Entity.AllowedScopes = new List<string>
                {
                    IdentityServerConstants.StandardScopes.OpenId,
                    IdentityServerConstants.StandardScopes.Profile,
                    IdentityServerConstants.StandardScopes.Email,
                    IdentityServerConstants.StandardScopes.Phone,
                    IdentityServerConstants.StandardScopes.Address
                };

                foreach (var scope in newClientScope)
                {
                    getClientById.Entity.AllowedScopes.Add(scope);
                }
            }

            var createClientResult = await _clientRepertory.UpdateClient(ClientMapper.ToEntity(getClientById.Entity), ct);

            if (createClientResult.IsOk)
                return ServiceResult<ClientDetailsResponse>.Ok(ClientMappers.Map(getClientById.Entity));

            _logger.LogError($"UpdateHybridClient, an error happened in UpdateClient : [{createClientResult.ErrorMessage}] for client id : [{clientId}]");
            return ServiceResult<ClientDetailsResponse>.Error(createClientResult.ErrorMessage);
        }

        public async Task<ServiceResultNoData> CreateAuthorizationCodeClient(string clientId,
            string clientName,
            IEnumerable<string> clientsApi,
            IEnumerable<string> redirectUrls,
            IEnumerable<string> postLogoutUrls,
            IEnumerable<string> corUrls,
            CancellationToken ct)
        {
            var getClientById = await _clientRepertory.GetClientById(clientId, ct);

            if (getClientById.IsError)
            {
                _logger.LogError($"CreateAuthorizationCodeClient, an error happened in GetClientById : [{getClientById.ErrorMessage}]");
                return ServiceResultNoData.Error(getClientById.ErrorMessage);
            }
            else if (getClientById.IsOk)
            {
                _logger.LogWarning($"CreateAuthorizationCodeClient, tried to create a client with an already existing Id : [{clientId}]");
                return ServiceResultNoData.Conflict($"The client with id : [{clientId}] already exist");
            }

            var clientToAdd = new Client
            {
                ClientId = clientId,
                ClientName = clientName,
                AllowedGrantTypes = GrantTypes.Code,
                RequirePkce = true,
                RequireClientSecret = false,
                RequireConsent = false,
                AccessTokenLifetime = _clientsSettings.ClientExpireToken,
                AllowedScopes =
                {
                    IdentityServerConstants.StandardScopes.OpenId,
                    IdentityServerConstants.StandardScopes.Profile,
                    IdentityServerConstants.StandardScopes.Email,
                    IdentityServerConstants.StandardScopes.Phone,
                    IdentityServerConstants.StandardScopes.Address
                },
                Claims = new List<Claim> { new Claim("ClientType", CustomJwtClaimTypes.AuthorizationCodeClient) },
                RedirectUris = redirectUrls.ToList(),
                UpdateAccessTokenClaimsOnRefresh = true,
                PostLogoutRedirectUris = postLogoutUrls.ToList(),
                AllowedCorsOrigins = corUrls.ToList(),
                AllowAccessTokensViaBrowser = true
            };

            foreach (var scope in clientsApi)
            {
                clientToAdd.AllowedScopes.Add(scope);
            }

            var createClientResult = await _clientRepertory.CreateClient(ClientMapper.ToEntity(clientToAdd));

            if (createClientResult.IsError)
                _logger.LogError($"CreateAuthorizationCodeClient, an error happened in CreateClient : [{createClientResult.ErrorMessage}], for client  Id : [{clientId}]");

            return ServiceResultNoData.FromRepositoryActionResult(createClientResult);
        }

        public async Task<ServiceResult<ClientDetailsResponse>> UpdateAuthorizationCodeClient(string clientId,
            IReadOnlyList<string> newClientScope,
            IReadOnlyList<string> newRedirectUrls,
            IReadOnlyList<string> newPostLogoutUrls,
            IReadOnlyList<string> newCorsUrls,
            CancellationToken ct)
        {
            var getClientById = await _clientRepertory.GetClientById(clientId, ct);

            if (getClientById.IsError)
            {
                _logger.LogError($"UpdateAuthorizationCodeClient, an error happened in GetClientById : [{getClientById.ErrorMessage}]");
                return ServiceResult<ClientDetailsResponse>.Error(getClientById.ErrorMessage);
            }
            else if (getClientById.IsNotFound)
            {
                _logger.LogWarning($"UpdateAuthorizationCodeClient, tried to update a client that does not exist with Id : [{clientId}]");
                return ServiceResult<ClientDetailsResponse>.NotFound($"The client with id : [{clientId}] cannot be found");
            }

            if (newRedirectUrls?.Any() == true)
            {
                getClientById.Entity.RedirectUris.Clear();

                getClientById.Entity.RedirectUris = newRedirectUrls.ToList();
            }

            if (newPostLogoutUrls?.Any() == true)
            {
                getClientById.Entity.PostLogoutRedirectUris.Clear();

                getClientById.Entity.PostLogoutRedirectUris = newPostLogoutUrls.ToList();
            }

            if (newCorsUrls?.Any() == true)
            {
                getClientById.Entity.AllowedCorsOrigins.Clear();

                getClientById.Entity.AllowedCorsOrigins = newCorsUrls.ToList();
            }

            if (newClientScope?.Any() == true)
            {
                getClientById.Entity.AllowedScopes = new List<string>
                {
                    IdentityServerConstants.StandardScopes.OpenId,
                    IdentityServerConstants.StandardScopes.Profile,
                    IdentityServerConstants.StandardScopes.Email,
                    IdentityServerConstants.StandardScopes.Phone,
                    IdentityServerConstants.StandardScopes.Address
                };
                
                foreach (var scope in newClientScope)
                {
                    getClientById.Entity.AllowedScopes.Add(scope);
                }
            }

            var createClientResult = await _clientRepertory.UpdateClient(ClientMapper.ToEntity(getClientById.Entity), ct);

            if (createClientResult.IsOk)
                return ServiceResult<ClientDetailsResponse>.Ok(ClientMappers.Map(getClientById.Entity));

            _logger.LogError($"UpdateAuthorizationCodeClient, an error happened in UpdateClient : [{createClientResult.ErrorMessage}], for client  Id : [{clientId}]");
            return ServiceResult<ClientDetailsResponse>.Error(createClientResult.ErrorMessage);
        }

        public async Task<ServiceResult<string>> CreateResourceClient(string clientId,
            string clientName,
            IEnumerable<string> clientsApi,
            CancellationToken ct)
        {
            var getClientById = await _clientRepertory.GetClientById(clientId, ct);

            if (getClientById.IsError)
            {
                _logger.LogError($"CreateResourceClient, an error happened in GetClientById : [{getClientById.ErrorMessage}]");
                return ServiceResult<string>.Error(getClientById.ErrorMessage);
            }
            else if (getClientById.IsOk)
            {
                _logger.LogWarning($"CreateResourceClient, tried to create a client with an already existing Id : [{clientId}]");
                return ServiceResult<string>.Conflict($"The client with id : [{clientId}] already exist");
            }

            var generateSecretResult = _passwordGeneratorService.GeneratePassword();

            if (generateSecretResult.IsError)
                return ServiceResult<string>.Error(generateSecretResult.ErrorMessage);

            var clientToAdd = new Client
            {
                ClientId = clientId,
                ClientName = clientName,
                AllowedGrantTypes = GrantTypes.ResourceOwnerPassword,
                ClientSecrets = { new Secret(generateSecretResult.Data.Sha256()) },
                RequireConsent = false,
                AllowedScopes =
                {
                    IdentityServerConstants.StandardScopes.OpenId,
                    IdentityServerConstants.StandardScopes.Profile,
                    IdentityServerConstants.StandardScopes.Email,
                    IdentityServerConstants.StandardScopes.Phone,
                    IdentityServerConstants.StandardScopes.Address
                },
                UpdateAccessTokenClaimsOnRefresh = true,
                Claims = new List<Claim> { new Claim("ClientType", CustomJwtClaimTypes.ResourceOwnerClient) }
            };

            foreach (var scope in clientsApi)
            {
                clientToAdd.AllowedScopes.Add(scope);
            }

            var createClientResult = await _clientRepertory.CreateClient(ClientMapper.ToEntity(clientToAdd));

            if (createClientResult.IsOk)
                return ServiceResult<string>.Ok(generateSecretResult.Data);

            _logger.LogError($"CreateResourceClient, an error happened in CreateClient : [{createClientResult.ErrorMessage}], for client  Id : [{clientId}]");
            return ServiceResult<string>.Error(createClientResult.ErrorMessage);
        }

        public async Task<ServiceResult<ClientDetailsResponse>> UpdateResourceOwnerClient(string clientId,
            IEnumerable<string> newClientScope,
            CancellationToken ct)
        {
            var getClientById = await _clientRepertory.GetClientById(clientId, ct);

            if (getClientById.IsError)
            {
                _logger.LogError($"UpdateResourceOwnerClient, an error happened in GetClientById : [{getClientById.ErrorMessage}]");
                return ServiceResult<ClientDetailsResponse>.Error(getClientById.ErrorMessage);
            }
            else if (getClientById.IsNotFound)
            {
                _logger.LogWarning($"UpdateResourceOwnerClient, tried to update a client that does not exist with Id : [{clientId}]");
                return ServiceResult<ClientDetailsResponse>.NotFound($"The client with id : [{clientId}] cannot be found");
            }

            if (getClientById.Entity.AllowedGrantTypes.All(gt => GrantTypes.ResourceOwnerPassword.Contains(gt)) == false)
            {
                _logger.LogWarning($"UpdateResourceOwnerClient, tried to update the client with Id : [{clientId}] but grantType Does not match");
                return ServiceResult<ClientDetailsResponse>.Conflict($"UpdateResourceOwnerClient, tried to update the client with Id : [{clientId}] but grantType Does not match");
            }

            getClientById.Entity.AllowedScopes = new List<string>
            {
                IdentityServerConstants.StandardScopes.OpenId,
                IdentityServerConstants.StandardScopes.Profile,
                IdentityServerConstants.StandardScopes.Email,
                IdentityServerConstants.StandardScopes.Phone,
                IdentityServerConstants.StandardScopes.Address
            };

            foreach (var scope in newClientScope)
            {
                getClientById.Entity.AllowedScopes.Add(scope);
            }

            var createClientResult = await _clientRepertory.UpdateClient(ClientMapper.ToEntity(getClientById.Entity), ct);

            if (createClientResult.IsOk)
                return ServiceResult<ClientDetailsResponse>.Ok(ClientMappers.Map(getClientById.Entity));

            _logger.LogError($"UpdateResourceOwnerClient, an error happened in UpdateClient : [{createClientResult.ErrorMessage}], for client  Id : [{clientId}]");
            return ServiceResult<ClientDetailsResponse>.Error(createClientResult.ErrorMessage);
        }

        public async Task<ServiceResult<GenerateNewSecretForClientResponse>> GenerateNewClientSecret(string clientId,
            CancellationToken ct)
        {
            var getClientById = await _clientRepertory.GetClientById(clientId, ct);

            if (getClientById.IsError)
            {
                _logger.LogError($"GenerateNewClientSecret, an error happened in GetClientById : [{getClientById.ErrorMessage}]");
                return ServiceResult<GenerateNewSecretForClientResponse>.Error(getClientById.ErrorMessage);
            }
            else if (getClientById.IsNotFound)
            {
                _logger.LogWarning($"GenerateNewClientSecret, tried to update a client that does not exist with Id : [{clientId}]");
                return ServiceResult<GenerateNewSecretForClientResponse>.NotFound(getClientById.ErrorMessage);
            }

            var generateSecretResult = _passwordGeneratorService.GeneratePassword();

            if (generateSecretResult.IsError)
                return ServiceResult<GenerateNewSecretForClientResponse>.Error(generateSecretResult.ErrorMessage);
            
            getClientById.Entity.ClientSecrets.Clear();

            getClientById.Entity.ClientSecrets.Add(new Secret(generateSecretResult.Data.Sha256()));

            var createClientResult = await _clientRepertory.UpdateClientPassword(getClientById.Entity, ct);

            if (createClientResult.IsOk)
                return ServiceResult<GenerateNewSecretForClientResponse>.Ok(new GenerateNewSecretForClientResponse 
                    {ClientSecret = generateSecretResult.Data, ClientId = clientId});

            _logger.LogError($"GenerateNewClientSecret, an error happened in UpdateClient : [{createClientResult.ErrorMessage}], for client  Id : [{clientId}]");
            return ServiceResult<GenerateNewSecretForClientResponse>.Error(createClientResult.ErrorMessage);
        }

        public async Task<ServiceResult<Client>> IsClientEnabled(string clientId)
        {
            var isClientEnabledResult = await _clientRepertory.IsClientEnabled(clientId);

            if (isClientEnabledResult.IsError)
                _logger.LogError($"IsClientEnabled, an error happened : [{isClientEnabledResult.ErrorMessage}]");

            return ServiceResult<Client>.FromRepositoryActionResult(isClientEnabledResult);
        }
    }
}
