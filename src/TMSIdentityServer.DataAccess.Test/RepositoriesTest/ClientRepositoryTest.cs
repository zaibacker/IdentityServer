using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FakeItEasy;
using IdentityServer4.EntityFramework.Interfaces;
using IdentityServer4.EntityFramework.Mappers;
using IdentityServer4.EntityFramework.Stores;
using IdentityServer4.Models;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using Shouldly;
using TMSIdentityServer.DataAccess.Repositories;

namespace TMSIdentityServer.DataAccess.Test.RepositoriesTest
{
    public class ClientRepositoryTest : BaseRepositoriesTest
    {
        [Test]
        public async Task GetClientList_NoInput_ReturnListOfClient()
        {
            //Arrange
            await using var context = GetConfigurationFakeContext("GetClientList");
            var clientRepository = GetFakeClientRepository(context);

            //Act
            var result = await clientRepository.GetClientList(CancellationToken.None);

            // Assert
            result.IsOk.ShouldBe(true);
            result.Entity.Count().ShouldBe(ClientList.Count);
        }

        [Test]
        public async Task GetClientById_clientId_ReturnCorrespondingClient()
        {
            //Arrange
            await using var context = GetConfigurationFakeContext("GetClientById");
            var clientRepository = GetFakeClientRepository(context);
            var validClientId = ClientList.First().ClientId;
            var notValidClientId = "notValidId";

            //Act
            var validResult = await clientRepository.GetClientById(validClientId, CancellationToken.None);
            var notValidResult = await clientRepository.GetClientById(notValidClientId, CancellationToken.None);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Entity.ClientId.ShouldBe(validClientId);

            notValidResult.IsOk.ShouldBe(false);
            notValidResult.IsError.ShouldBe(false);
            notValidResult.IsNotFound.ShouldBe(true);
            notValidResult.ErrorMessage.Contains("couldn't find the client").ShouldBe(true);
        }

        [Test]
        public async Task DeleteClientByClientId_clientId_ReturnSuccess()
        {
            //Arrange
            await using var context = GetConfigurationFakeContext("DeleteClient");
            var clientRepository = GetFakeClientRepository(context);
            var validClientId = ClientList.First().ClientId;
            var notValidClientId = "notValidId";

            //Act
            var validResult = await clientRepository.DeleteClient(validClientId, CancellationToken.None);
            var notValidResult = await clientRepository.DeleteClient(notValidClientId, CancellationToken.None);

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
            await using var context = GetConfigurationFakeContext("IsClientEnabled");
            var clientRepository = GetFakeClientRepository(context);
            var validClientId = ClientList.First().ClientId;
            var notValidClientId = ClientList.First(x => x.Enabled == false).ClientId;

            //Act
            var validResult = await clientRepository.IsClientEnabled(validClientId);
            var notValidResult = await clientRepository.IsClientEnabled(notValidClientId);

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
        public async Task UpdateClientPassword_ClientToUpdate_ReturnSuccess()
        {
            //Arrange
            await using var context = GetConfigurationFakeContext("UpdateClientPassword");
            var clientRepository = GetFakeClientRepository(context);
            var validClientId = ClientList.First().ToModel();
            validClientId.ClientSecrets.Clear();

            validClientId.ClientSecrets.Add(new Secret("thisIsATest".Sha256()));
            //Act
            var validResult = await clientRepository.UpdateClientPassword(validClientId, CancellationToken.None);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.IsError.ShouldBe(false);
            validResult.IsNotFound.ShouldBe(false);
        }

        [Test]
        public async Task CreateClient_ClientToCreate_ReturnSuccess()
        {
            //Arrange
            await using var context = GetConfigurationFakeContext("CreateClient");
            var clientRepository = GetFakeClientRepository(context);
            var validClient = new Client
            {
                ClientId = "new client",
                ClientName = "new client",
                AllowedScopes = new List<string> { "scope1" },
                RedirectUris = new List<string> { "https://test.test" },
                PostLogoutRedirectUris = new List<string> { "https://test.test" }
            };

            var alreadyExistingClient = ClientList.First();

            //Act
            var validResult = await clientRepository.CreateClient(validClient.ToEntity());

            var notValidResult = await clientRepository.CreateClient(alreadyExistingClient);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.IsError.ShouldBe(false);
            validResult.IsNotFound.ShouldBe(false);

            notValidResult.IsOk.ShouldBe(false);
            notValidResult.IsError.ShouldBe(true);
            notValidResult.IsNotFound.ShouldBe(false);
        }

        [Test]
        public async Task UpdateHybridClient_hybridClientUpdatedParameters_ReturnUpdatedClient()
        {
            //Arrange
            await using var context = GetConfigurationFakeContext("UpdateClient");
            var clientRepository = GetFakeClientRepository(context);
            var validClient = ClientList.First();

            var notExistingExistingClient = new Client
            {
                ClientId = "not existing client",
                ClientName = "not existing client",
                AllowedScopes = new List<string> { "scope1" },
                RedirectUris = new List<string> { "https://test.test" },
                PostLogoutRedirectUris = new List<string> { "https://test.test" }
            };

            //Act
            var validResult = await clientRepository.UpdateClient(validClient, CancellationToken.None);

            var notValidResult = await clientRepository.UpdateClient(notExistingExistingClient.ToEntity(), CancellationToken.None);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.IsError.ShouldBe(false);

            notValidResult.IsOk.ShouldBe(false);
            notValidResult.IsError.ShouldBe(true);
        }

        private ClientRepository GetFakeClientRepository(IConfigurationDbContext context)
        {
            var clientLogger = A.Fake<ILogger<ClientStore>>();

            return new ClientRepository(context, new ClientStore(context, clientLogger));
        }
    }
}
