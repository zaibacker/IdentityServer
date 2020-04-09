using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IdentityServer4.Models;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Services.ClientService
{
    public interface IClientService
    {
        Task<ServiceResult<IEnumerable<ClientDetailsResponse>>> GetClientList(CancellationToken ct);

        Task<ServiceResult<ClientDetailsResponse>> GetClientById(string clientId, CancellationToken ct);

        Task<ServiceResultNoData> DeleteClientByClientId(string clientId, CancellationToken ct);

        Task<ServiceResult<string>> CreateHybridClient(string clientId,
            string clientName,
            IEnumerable<string> clientsApi,
            IEnumerable<string> redirectUrls,
            CancellationToken ct);

        Task<ServiceResultNoData> CreateAuthorizationCodeClient(string clientId,
            string clientName,
            IEnumerable<string> clientsApi,
            IEnumerable<string> redirectUrls,
            IEnumerable<string> postLogoutUrls,
            IEnumerable<string> corUrls,
            CancellationToken ct);
        
        Task<ServiceResult<string>> CreateResourceClient(string clientId, string clientName,
            IEnumerable<string> clientsApi,
            CancellationToken ct);

        Task<ServiceResult<Client>> IsClientEnabled(string clientId);

        Task<ServiceResult<ClientDetailsResponse>> UpdateHybridClient(string clientId,
            IReadOnlyList<string> newClientScope,
            IReadOnlyList<string> newRedirectUrls,
            CancellationToken ct);

        Task<ServiceResult<ClientDetailsResponse>> UpdateAuthorizationCodeClient(string clientId,
            IReadOnlyList<string> newClientScope,
            IReadOnlyList<string> newRedirectUrls,
            IReadOnlyList<string> newPostLogoutUrls,
            IReadOnlyList<string> newCorsUrls,
            CancellationToken ct);
        
        Task<ServiceResult<ClientDetailsResponse>> UpdateResourceOwnerClient(string clientId,
            IEnumerable<string> newClientScope,
            CancellationToken ct);

        Task<ServiceResult<GenerateNewSecretForClientResponse>> GenerateNewClientSecret(string clientId,
            CancellationToken ct);
    }
}