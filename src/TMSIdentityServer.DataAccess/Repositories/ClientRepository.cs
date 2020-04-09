using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using IdentityServer4.EntityFramework.Interfaces;
using IdentityServer4.EntityFramework.Mappers;
using IdentityServer4.Models;
using IdentityServer4.Stores;
using Microsoft.EntityFrameworkCore;
using TMSIdentityServer.DataAccess.DbQueries;
using TMSIdentityServer.DataAccess.Repositories.Interfaces;
using TMSIdentityServer.DataAccess.ResultModel;
using ClientEntity = IdentityServer4.EntityFramework.Entities.Client;

namespace TMSIdentityServer.DataAccess.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly IConfigurationDbContext _context;
        private readonly IClientStore _clientStore;

        public ClientRepository(IConfigurationDbContext context,
                               IClientStore clientStore)
        {
            _context = context;
            _clientStore = clientStore;
        }

        public async Task<RepertoryResult<IEnumerable<Client>>> GetClientList(CancellationToken ct)
        {
            try
            {
                var clientList = await _context.Clients
                    .GetClients()
                    .ToListAsync(ct);

                return RepertoryResult<IEnumerable<Client>>.Ok(clientList.Select(ClientMappers.ToModel));
            }
            catch (Exception e)
            {
                return RepertoryResult<IEnumerable<Client>>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<Client>> GetClientById(string clientId, CancellationToken ct)
        {
            try
            {
                var getClientResult = await _context.Clients
                    .GetClientFullDetailsByClientId(clientId)
                    .SingleOrDefaultAsync(ct);

                if (getClientResult == null)
                    return RepertoryResult<Client>.NotFound($"GetClientById, We couldn't find the client : [{clientId}]");

                return RepertoryResult<Client>.Ok(getClientResult.ToModel());
            }
            catch (Exception e)
            {
                return RepertoryResult<Client>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<Client>> GetFullClientByClientId(string clientId, CancellationToken ct)
        {
            try
            {
                var clientToEdit = await _context.Clients
                    .GetClientFullDetailsByClientId(clientId)
                    .SingleOrDefaultAsync(ct);

                if (clientToEdit == null)
                    return RepertoryResult<Client>.NotFound($"GetFullClientByClientId, We couldn't find the client : [{clientId}]");

                return RepertoryResult<Client>.Ok(clientToEdit.ToModel());
            }
            catch (Exception e)
            {
                return RepertoryResult<Client>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResultNoData> DeleteClient(string clientId, CancellationToken ct)
        {
            try
            {
                var clientToDelete = await _context.Clients
                    .GetClientByClientId(clientId)
                    .SingleOrDefaultAsync(ct);
                
                if (clientToDelete == null)
                    return RepertoryResultNoData.NotFound($"DeleteClient, We couldn't find the client : [{clientId}]");

                _context.Clients.Remove(clientToDelete);

                var result = await _context.SaveChangesAsync();

                if(result > 0)
                    return RepertoryResultNoData.Ok();
                
                return RepertoryResultNoData.Error("Using DeleteClient, we couldn't delete the client");
            }
            catch (Exception e)
            {
                return RepertoryResultNoData.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResultNoData> CreateClient(ClientEntity clientToCreate)
        {
            //todo -> hint for need of different css / login html per client
            //add it here in the client properties ?
            try
            {
                await _context.Clients.AddAsync(clientToCreate);

                var result = await _context.SaveChangesAsync();

                if (result > 0)
                    return RepertoryResultNoData.Ok();

                return RepertoryResultNoData.Error("Using CreateClient, we couldn't create the client");
            }
            catch (Exception e)
            {
                return RepertoryResultNoData.Error(e, e.Message);
            }
        }

        //todo this need to be tested
        public async Task<RepertoryResultNoData> UpdateClient(ClientEntity clientToUpdate, CancellationToken ct)
        {
            try
            {
                var clientToUpdateFullDetails = await _context.Clients
                    .GetClientByClientId(clientToUpdate.ClientId)
                    .SingleOrDefaultAsync(ct);

                clientToUpdateFullDetails.AllowedScopes = clientToUpdate.AllowedScopes;
                clientToUpdateFullDetails.RedirectUris = clientToUpdate.RedirectUris;
                clientToUpdateFullDetails.PostLogoutRedirectUris = clientToUpdate.PostLogoutRedirectUris;
                clientToUpdateFullDetails.AllowedCorsOrigins = clientToUpdate.AllowedCorsOrigins;

                _context.Clients.Update(clientToUpdateFullDetails);

                var result = await _context.SaveChangesAsync();

                if (result > 0)
                    return RepertoryResultNoData.Ok();

                return RepertoryResultNoData.Error("Using UpdateClient, we couldn't update the client");
            }
            catch (Exception e)
            {
                return RepertoryResultNoData.Error(e, e.Message);
            }
        }
        
        public async Task<RepertoryResultNoData> UpdateClientPassword(Client clientToUpdate, CancellationToken ct)
        {
            try
            {
                var clientToUpdateFullDetails = await _context.Clients
                    .GetClientByClientId(clientToUpdate.ClientId)
                    .SingleOrDefaultAsync(ct);

                var clientToUpdateNewValue = clientToUpdate.ToEntity();
                
                clientToUpdateFullDetails.ClientSecrets = clientToUpdateNewValue.ClientSecrets;

                _context.Clients.Update(clientToUpdateFullDetails);

                var result = await _context.SaveChangesAsync();

                if (result > 0)
                    return RepertoryResultNoData.Ok();

                return RepertoryResultNoData.Error("Using UpdateClient, we couldn't update the client");
            }
            catch (Exception e)
            {
                return RepertoryResultNoData.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<Client>> IsClientEnabled(string clientId)
        {
            try
            {
                var client = await _clientStore.FindEnabledClientByIdAsync(clientId);

                if (client != null)
                {
                    return RepertoryResult<Client>.Ok(client);
                }

                return RepertoryResult<Client>.NotFound($"IsClientEnabled, client doesn't exist : [{clientId}]");
            }
            catch (Exception e)
            {
                return RepertoryResult<Client>.Error(e, e.Message);
            }
        }
        
        public async Task<RepertoryResult<List<string>>> DoClientUseScopeByName(string scopeName, CancellationToken ct)
        {
            try
            {
                var listOfClientUsingScope = await _context.Clients
                    .GetListOfClientIdUsingScope(scopeName)
                    .ToListAsync(ct);

                if (listOfClientUsingScope.Any())
                {
                    return RepertoryResult<List<string>>.Ok(listOfClientUsingScope);
                }

                return RepertoryResult<List<string>>.NotFound($"DoClientUseScopeByName, not client are using the scope : [{scopeName}]");
            }
            catch (Exception e)
            {
                return RepertoryResult<List<string>>.Error(e, e.Message);
            }
        }
    }
}
