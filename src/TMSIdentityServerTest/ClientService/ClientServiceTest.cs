using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FakeItEasy;
using IdentityServer4;
using IdentityServer4.EntityFramework.Interfaces;
using IdentityServer4.EntityFramework.Mappers;
using IdentityServer4.EntityFramework.Stores;
using IdentityServer4.Models;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using Shouldly;
using TMSIdentityServer.DataAccess.Repositories;
using TMSIdentityServer.Services.PasswordGenerator;
using TMSIdentityServer.Shared.Models.Configurations;

namespace TMSIdentityServer.Services.Test.ClientService
{
    public class ClientServiceTest :BaseServiceTest
    {
        [Test]
        public async Task GetClientList_NoInput_ReturnListOfClient()
        {
            //Arrange
            await using var context = GetFakeConfigContextContext("GetClientList");
            var clientService = GetFakeClientService(context);

            //Act
            var result = await clientService.GetClientList(CancellationToken.None);

            // Assert
            result.IsOk.ShouldBe(true);
            result.Data.Count().ShouldBe(ClientList.Count);
        }

        [Test]
        public async Task GetClientById_clientId_ReturnCorrespondingClient()
        {
            //Arrange
            await using var context = GetFakeConfigContextContext("GetClientById");
            var clientService = GetFakeClientService(context);
            var validClientId = ClientList.First().ClientId;
            var notValidClientId = "notValidId";

            //Act
            var validResult = await clientService.GetClientById(validClientId, CancellationToken.None);
            var notValidResult = await clientService.GetClientById(notValidClientId, CancellationToken.None);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Data.ClientId.ShouldBe(validClientId);

            notValidResult.IsOk.ShouldBe(false);
            notValidResult.IsError.ShouldBe(false);
            notValidResult.IsNotFound.ShouldBe(true);
            notValidResult.ErrorMessage.Contains("couldn't find the client").ShouldBe(true);
        }

        [Test]
        public async Task DeleteClientByClientId_clientId_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeConfigContextContext("DeleteClientByClientId");
            var clientService = GetFakeClientService(context);
            var validClientId = ClientList.First().ClientId;
            var notValidClientId = "notValidId";

            //Act
            var validResult = await clientService.DeleteClientByClientId(validClientId, CancellationToken.None);
            var notValidResult = await clientService.DeleteClientByClientId(notValidClientId, CancellationToken.None);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.IsError.ShouldBe(false);
            validResult.IsNotFound.ShouldBe(false);

            notValidResult.IsOk.ShouldBe(false);
            notValidResult.IsError.ShouldBe(false);
            notValidResult.IsNotFound.ShouldBe(true);
            notValidResult.ErrorMessage.Contains("couldn't find the client").ShouldBe(true);
        }

        [Test]
        public async Task IsClientEnabled_clientId_ReturnRelatedClient()
        {
            //Arrange
            await using var context = GetFakeConfigContextContext("IsClientEnabled");
            var clientService = GetFakeClientService(context);
            var validClientId = ClientList.First().ClientId;
            var notValidClientId = ClientList.First(x => x.Enabled == false).ClientId;

            //Act
            var validResult = await clientService.IsClientEnabled(validClientId);
            var notValidResult = await clientService.IsClientEnabled(notValidClientId);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.IsError.ShouldBe(false);
            validResult.IsNotFound.ShouldBe(false);

            notValidResult.IsOk.ShouldBe(false);
            notValidResult.IsError.ShouldBe(false);
            notValidResult.IsNotFound.ShouldBe(true);
            notValidResult.ErrorMessage.Contains("client doesn't exist").ShouldBe(true);
        }

        [Test]
        public async Task GenerateNewClientSecret_clientId_ReturnClientIdAndNewSecret()
        {
            //Arrange
            await using var context = GetFakeConfigContextContext("GenerateNewClientSecret");
            var clientService = GetFakeClientService(context);
            var validClientId = ClientList.First().ClientId;
            var notValidClientId = "doesNotExist";

            //Act
            var validResult = await clientService.GenerateNewClientSecret(validClientId, CancellationToken.None);
            var notValidResult = await clientService.GenerateNewClientSecret(notValidClientId, CancellationToken.None);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.IsError.ShouldBe(false);
            validResult.IsNotFound.ShouldBe(false);
            validResult.Data.ClientSecret.Length.ShouldBe(PasswordGeneratorConfig.PasswordLength);
            validResult.Data.ClientId.ShouldBe(validClientId);

            notValidResult.IsOk.ShouldBe(false);
            notValidResult.IsError.ShouldBe(false);
            notValidResult.IsNotFound.ShouldBe(true);
            notValidResult.ErrorMessage.Contains($"We couldn't find the client : [{notValidClientId}]").ShouldBe(true);
        }

        [Test]
        public async Task CreateHybridClient_hybridClientDesiredParameters_ReturnNewClientSecret()
        {
            //Arrange
            await using var context = GetFakeConfigContextContext("CreateHybridClient");
            var clientService = GetFakeClientService(context);
            var validClient = new Client
            {
                ClientId = "new client",
                ClientName = "new client",
                AllowedScopes = new List<string> { "scope1" },
                RedirectUris = new List<string> { "https://test.test" },
                PostLogoutRedirectUris = new List<string> { "https://test.test" }
            };

            var alreadyExistingClient = ClientList.First().ToModel();

            //Act
            var validResult = await clientService.CreateHybridClient(validClient.ClientId,
                validClient.ClientName,
                validClient.AllowedScopes,
                validClient.RedirectUris,
                CancellationToken.None);
            
            var notValidResult = await clientService.CreateHybridClient(alreadyExistingClient.ClientId,
                alreadyExistingClient.ClientName,
                alreadyExistingClient.AllowedScopes,
                alreadyExistingClient.RedirectUris,
                CancellationToken.None);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.IsError.ShouldBe(false);
            validResult.IsNotFound.ShouldBe(false);
            validResult.Data.Length.ShouldBe(PasswordGeneratorConfig.PasswordLength);

            notValidResult.IsOk.ShouldBe(false);
            notValidResult.IsError.ShouldBe(false);
            notValidResult.IsNotFound.ShouldBe(false);
            notValidResult.IsConflict.ShouldBe(true);
            notValidResult.ErrorMessage.Contains($"The client with id : [{alreadyExistingClient.ClientId}] already exist").ShouldBe(true);
        }

        [Test]
        public async Task CreateAuthorizationCodeClient_codeClientDesiredParameters_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeConfigContextContext("CreateAuthorizationCodeClient");
            var clientService = GetFakeClientService(context);
            var validClient = new Client
            {
                ClientId = "new client",
                ClientName = "new client",
                AllowedScopes = new List<string> { "scope1" },
                RedirectUris = new List<string> { "https://test.test" },
                PostLogoutRedirectUris = new List<string> { "https://test.test" },
                AllowedCorsOrigins = new List<string> { "https://test.test" }
            };

            var alreadyExistingClient = ClientList.First().ToModel();

            //Act
            var validResult = await clientService.CreateAuthorizationCodeClient(validClient.ClientId,
                validClient.ClientName,
                validClient.AllowedScopes,
                validClient.RedirectUris,
                validClient.PostLogoutRedirectUris,
                validClient.AllowedCorsOrigins,
                CancellationToken.None);

            var notValidResult = await clientService.CreateAuthorizationCodeClient(alreadyExistingClient.ClientId,
                alreadyExistingClient.ClientName,
                alreadyExistingClient.AllowedScopes,
                alreadyExistingClient.RedirectUris,
                alreadyExistingClient.PostLogoutRedirectUris,
                alreadyExistingClient.AllowedCorsOrigins,
                CancellationToken.None);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.IsError.ShouldBe(false);
            validResult.IsNotFound.ShouldBe(false);

            notValidResult.IsOk.ShouldBe(false);
            notValidResult.IsError.ShouldBe(false);
            notValidResult.IsNotFound.ShouldBe(false);
            notValidResult.IsConflict.ShouldBe(true);
            notValidResult.ErrorMessage.Contains($"The client with id : [{alreadyExistingClient.ClientId}] already exist").ShouldBe(true);
        }

        [Test]
        public async Task CreateResourceClient_ResourceOwnerClientDesiredParameters_ReturnNewClientSecret()
        {
            //Arrange
            await using var context = GetFakeConfigContextContext("CreateResourceClient");
            var clientService = GetFakeClientService(context);
            var validClient = new Client
            {
                ClientId = "new client",
                ClientName = "new client",
                AllowedScopes = new List<string> { "scope1" }
            };

            var alreadyExistingClient = ClientList.First().ToModel();

            //Act
            var validResult = await clientService.CreateResourceClient(validClient.ClientId,
                validClient.ClientName,
                validClient.AllowedScopes,
                CancellationToken.None);

            var notValidResult = await clientService.CreateResourceClient(alreadyExistingClient.ClientId,
                alreadyExistingClient.ClientName,
                alreadyExistingClient.AllowedScopes,
                CancellationToken.None);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.IsError.ShouldBe(false);
            validResult.IsNotFound.ShouldBe(false);
            validResult.Data.Length.ShouldBe(PasswordGeneratorConfig.PasswordLength);

            notValidResult.IsOk.ShouldBe(false);
            notValidResult.IsError.ShouldBe(false);
            notValidResult.IsNotFound.ShouldBe(false);
            notValidResult.IsConflict.ShouldBe(true);
            notValidResult.ErrorMessage.Contains($"The client with id : [{alreadyExistingClient.ClientId}] already exist").ShouldBe(true);
        }

        [Test]
        public async Task UpdateHybridClient_hybridClientUpdatedParameters_ReturnUpdatedClient()
        {
            //Arrange
            await using var context = GetFakeConfigContextContext("UpdateHybridClient");
            var clientService = GetFakeClientService(context);
            var validClient = ClientList.First().ToModel();

            var notExistingExistingClient =  new Client
            {
                ClientId = "not existing client",
                ClientName = "not existing client",
                AllowedScopes = new List<string> { "scope1" },
                RedirectUris = new List<string> { "https://test.test" },
                PostLogoutRedirectUris = new List<string> { "https://test.test" }
            };

            //Act
            var validResult = await clientService.UpdateHybridClient(validClient.ClientId,
                new List<string> { "toUpdate" }, 
                validClient.RedirectUris.ToList(),
                CancellationToken.None);

            var notValidResult = await clientService.UpdateHybridClient(notExistingExistingClient.ClientId,
                notExistingExistingClient.AllowedScopes.ToList(),
                notExistingExistingClient.RedirectUris.ToList(),
                CancellationToken.None);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.IsError.ShouldBe(false);
            validResult.IsNotFound.ShouldBe(false);
            validResult.Data.AllowedScopes.ShouldBe(new List<string>
            {
                IdentityServerConstants.StandardScopes.OpenId,
                IdentityServerConstants.StandardScopes.Profile,
                IdentityServerConstants.StandardScopes.Email,
                IdentityServerConstants.StandardScopes.Phone,
                IdentityServerConstants.StandardScopes.Address,
                "toUpdate"
            });

            notValidResult.IsOk.ShouldBe(false);
            notValidResult.IsError.ShouldBe(false);
            notValidResult.IsNotFound.ShouldBe(true);
            notValidResult.ErrorMessage.Contains($"The client with id : [{notExistingExistingClient.ClientId}] cannot be found").ShouldBe(true);
        }

        [Test]
        public async Task UpdateAuthorizationCodeClient_codeClientUpdateParameters_ReturnUpdatedClient()
        {
            //Arrange
            await using var context = GetFakeConfigContextContext("UpdateAuthorizationCodeClient");
            var clientService = GetFakeClientService(context);
            var existingExistingClient = ClientList.First().ToModel();

            var notExistingExistingClient = new Client
            {
                ClientId = "not existing client",
                ClientName = "not existing client",
                AllowedScopes = new List<string> { "scope1" },
                RedirectUris = new List<string> { "https://test.test" },
                PostLogoutRedirectUris = new List<string> { "https://test.test" },
                AllowedCorsOrigins = new List<string> { "https://test.test" }
            };

            //Act
            var validResult = await clientService.UpdateAuthorizationCodeClient(existingExistingClient.ClientId,
                existingExistingClient.AllowedScopes.ToList(),
                new List<string> { "https://test.test" },
                existingExistingClient.PostLogoutRedirectUris.ToList(),
                existingExistingClient.AllowedCorsOrigins.ToList(),
                CancellationToken.None);

            var notValidResult = await clientService.UpdateAuthorizationCodeClient(notExistingExistingClient.ClientId,
                notExistingExistingClient.AllowedScopes.ToList(),
                notExistingExistingClient.RedirectUris.ToList(),
                notExistingExistingClient.PostLogoutRedirectUris.ToList(),
                notExistingExistingClient.AllowedCorsOrigins.ToList(),
                CancellationToken.None);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.IsError.ShouldBe(false);
            validResult.IsNotFound.ShouldBe(false);
            validResult.Data.RedirectUris.ShouldBe(new List<string> { "https://test.test" });

            notValidResult.IsOk.ShouldBe(false);
            notValidResult.IsError.ShouldBe(false);
            notValidResult.IsNotFound.ShouldBe(true);
            notValidResult.ErrorMessage.Contains($"The client with id : [{notExistingExistingClient.ClientId}] cannot be found").ShouldBe(true);
        }

        [Test]
        public async Task UpdateResourceOwnerClient_ResourceOwnerClientUpdatedParameters_ReturnUpdatedClient()
        {
            //Arrange
            await using var context = GetFakeConfigContextContext("UpdateResourceOwnerClient");
            var clientService = GetFakeClientService(context);
            var existingExistingClient = ClientList.First();

            var notExistingExistingClient = new Client
            {
                ClientId = "not existing client",
                ClientName = "not existing client",
                AllowedScopes = new List<string> { "scope1" }
            };

            //Act
            var validResult = await clientService.UpdateResourceOwnerClient(existingExistingClient.ClientId,
                new List<string> { "toUpdate" },
                CancellationToken.None);

            var notValidResult = await clientService.UpdateResourceOwnerClient(notExistingExistingClient.ClientId,
                notExistingExistingClient.AllowedScopes.ToList(),
                CancellationToken.None);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.IsError.ShouldBe(false);
            validResult.IsNotFound.ShouldBe(false);
            validResult.Data.AllowedScopes.ShouldBe(new List<string>
            {
                IdentityServerConstants.StandardScopes.OpenId,
                IdentityServerConstants.StandardScopes.Profile,
                IdentityServerConstants.StandardScopes.Email,
                IdentityServerConstants.StandardScopes.Phone,
                IdentityServerConstants.StandardScopes.Address,
                "toUpdate"
            });

            notValidResult.IsOk.ShouldBe(false);
            notValidResult.IsError.ShouldBe(false);
            notValidResult.IsNotFound.ShouldBe(true);
            notValidResult.ErrorMessage.Contains($"The client with id : [{notExistingExistingClient.ClientId}] cannot be found").ShouldBe(true);
        }
        private Services.ClientService.ClientService GetFakeClientService(IConfigurationDbContext context)
        {
            var clientLogger = A.Fake<ILogger<ClientStore>>();
            var clientServiceFakeLogger = A.Fake<ILogger<Services.ClientService.ClientService>>();
            var passGeneratorFakeLogger = A.Fake<ILogger<PasswordGeneratorService>>();


            return new Services.ClientService.ClientService(new ClientRepository(context, new ClientStore(context, clientLogger)),
                new ClientsSettings(),
                new PasswordGeneratorService(passGeneratorFakeLogger, PasswordGeneratorConfig),
                clientServiceFakeLogger);
        }

    }
}
