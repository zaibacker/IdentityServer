using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FakeItEasy;
using IdentityServer4.EntityFramework.Interfaces;
using IdentityServer4.EntityFramework.Stores;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using Shouldly;
using TMSIdentityServer.DataAccess.Repositories;
using TMSIdentityServer.Services.ClientService;
using TMSIdentityServer.Services.PasswordGenerator;
using TMSIdentityServer.Shared.Models.Configurations;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;
using TMSIdentityServer.Web.Api.Admin;

namespace TMSIdentityServer.Web.Test.Api.Admin
{
    public class ClientControllerTest : BaseControllerTest
    {
        [Test]
        public async Task GetClientList_NoInput_ReturnListOfClient()
        {
            //Arrange
            await using var context = GetConfigurationFakeContext("GetClientList");
            var clientController = GetFakeClientController(context);

            //Act
            var result = await clientController.GetClientList(CancellationToken.None);

            // Assert
            result.ShouldNotBeNull();
            (result as OkObjectResult).ShouldNotBeNull();
            (result as OkObjectResult).StatusCode.ShouldBe(StatusCodes.Status200OK);
            (result as OkObjectResult).Value.ShouldBeOfType(typeof(List<ClientDetailsResponse>));
            ((result as OkObjectResult).Value as List<ClientDetailsResponse>)?.Count.ShouldBe(ClientList.Count);
            ((result as OkObjectResult).Value as List<ClientDetailsResponse>)?.All(a =>
                ClientList.Any(p => p.ClientId == a.ClientId)).ShouldBe(true);
        }

        [Test]
        public async Task GetClientDetailsByClientId_ClientId_ReturnClientDetails()
        {
            //Arrange
            await using var context = GetConfigurationFakeContext("GetClientDetailsByClientId");
            var clientController = GetFakeClientController(context);
            var validId = ClientList.First().ClientId;
            var notValidName = "nonexistent";

            //Act
            var validResult = await clientController.GetClientDetailsByClientId(validId, CancellationToken.None);
            var notValidResult = await clientController.GetClientDetailsByClientId(notValidName, CancellationToken.None);

            // Assert
            validResult.ShouldNotBeNull();
            (validResult as OkObjectResult).ShouldNotBeNull();
            (validResult as OkObjectResult).StatusCode.ShouldBe(StatusCodes.Status200OK);
            (validResult as OkObjectResult).Value.ShouldBeOfType(typeof(ClientDetailsResponse));
            ((validResult as OkObjectResult).Value as ClientDetailsResponse)?.ClientId.ShouldBe(validId);

            notValidResult.ShouldNotBeNull();
            (notValidResult as NotFoundObjectResult).ShouldNotBeNull();
            (notValidResult as NotFoundObjectResult).StatusCode.ShouldBe(StatusCodes.Status404NotFound);
        }

        [Test]
        public async Task GenerateNewClientSecretAndReplace_ClientId_ReturnGenerateNewSecretForClientResponse()
        {
            //Arrange
            await using var context = GetConfigurationFakeContext("GenerateNewClientSecretAndReplace");
            var clientController = GetFakeClientController(context);
            var validId = ClientList.First().ClientId;
            var notValidName = "nonexistent";

            //Act
            var validResult = await clientController.GenerateNewClientSecretAndReplace(validId, CancellationToken.None);
            var notValidResult = await clientController.GenerateNewClientSecretAndReplace(notValidName, CancellationToken.None);

            // Assert
            validResult.ShouldNotBeNull();
            (validResult as OkObjectResult).ShouldNotBeNull();
            (validResult as OkObjectResult).StatusCode.ShouldBe(StatusCodes.Status200OK);
            (validResult as OkObjectResult).Value.ShouldBeOfType(typeof(GenerateNewSecretForClientResponse));
            ((validResult as OkObjectResult).Value as GenerateNewSecretForClientResponse)?.ClientId.ShouldBe(validId);

            notValidResult.ShouldNotBeNull();
            (notValidResult as NotFoundObjectResult).ShouldNotBeNull();
            (notValidResult as NotFoundObjectResult).StatusCode.ShouldBe(StatusCodes.Status404NotFound);
        }

        private ClientController GetFakeClientController(IConfigurationDbContext context)
        {
            var clientControllerFakeLogger = A.Fake<ILogger<ClientController>>();
            var clientServiceFakeLogger = A.Fake<ILogger<ClientService>>();
            var passGeneratorFakeLogger = A.Fake<ILogger<PasswordGeneratorService>>();
            var clientStoreLogger = A.Fake<ILogger<ClientStore>>();


            return new ClientController(clientControllerFakeLogger,
                new ClientService(new ClientRepository(context, new ClientStore(context, clientStoreLogger)),
                    new ClientsSettings(),
                    new PasswordGeneratorService(passGeneratorFakeLogger, PasswordGeneratorConfig),
                    clientServiceFakeLogger));
        }
    }
}
