using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IdentityServer4.Models;
using TMSIdentityServer.DataAccess.ResultModel;
using ClientEntity = IdentityServer4.EntityFramework.Entities.Client;

namespace TMSIdentityServer.DataAccess.Repositories.Interfaces
{
    public interface IClientRepository
    {
        Task<RepertoryResult<IEnumerable<Client>>> GetClientList(CancellationToken ct);

        Task<RepertoryResult<Client>> GetClientById(string clientId, CancellationToken ct);

        Task<RepertoryResult<Client>> GetFullClientByClientId(string clientId, CancellationToken ct);

        Task<RepertoryResultNoData> DeleteClient(string clientId, CancellationToken ct);

        Task<RepertoryResultNoData> CreateClient(ClientEntity clientToCreate);

        Task<RepertoryResult<Client>> IsClientEnabled(string clientId);

        Task<RepertoryResultNoData> UpdateClient(ClientEntity clientToUpdate, CancellationToken ct);

        Task<RepertoryResultNoData> UpdateClientPassword(Client clientToUpdate, CancellationToken ct);

        Task<RepertoryResult<List<string>>> DoClientUseScopeByName(string scopeName, CancellationToken ct);
    }
}