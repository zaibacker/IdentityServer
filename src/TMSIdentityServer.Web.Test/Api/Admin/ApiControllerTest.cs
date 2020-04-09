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
using TMSIdentityServer.Services.ApiService;
using TMSIdentityServer.Shared.Models.WebApi.RequestObject;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;
using TMSIdentityServer.Web.Api.Admin;

namespace TMSIdentityServer.Web.Test.Api.Admin
{
    public class ApiControllerTest : BaseControllerTest
    {
        [Test]
        public async Task GetApiList_NoInput_ReturnApiList()
        {
            //Arrange
            await using var context = GetConfigurationFakeContext("GetApiList");
            var apiController = GetFakeApiController(context);

            //Act
            var result = await apiController.GetApiList();

            // Assert
            result.ShouldNotBeNull();
            (result as OkObjectResult).ShouldNotBeNull();
            (result as OkObjectResult).StatusCode.ShouldBe(StatusCodes.Status200OK);
            (result as OkObjectResult).Value.ShouldBeOfType(typeof(List<ApiResourceResponse>));
            ((result as OkObjectResult).Value as List<ApiResourceResponse>)?.Count.ShouldBe(ApiList.Count);
            ((result as OkObjectResult).Value as List<ApiResourceResponse>)?.All(a =>
                ApiList.Any(p => p.Name == a.ApiName)).ShouldBe(true);
        }

        [Test]
        public async Task GetApiByName_ApiName_ReturnApi()
        {
            //Arrange
            await using var context = GetConfigurationFakeContext("GetApiByName");
            var apiController = GetFakeApiController(context);

            var apiName = ApiList.First().Name;

            //Act
            var validResult = await apiController.GetApiByName(apiName, CancellationToken.None);
            var unValidResult = await apiController.GetApiByName(null, CancellationToken.None);

            // Assert
            validResult.ShouldNotBeNull();
            (validResult as OkObjectResult).ShouldNotBeNull();
            (validResult as OkObjectResult).StatusCode.ShouldBe(StatusCodes.Status200OK);
            (validResult as OkObjectResult).Value.ShouldBeOfType(typeof(ApiResourceResponse));
            ((validResult as OkObjectResult).Value as ApiResourceResponse)?.ApiName.ShouldBe(apiName);
            
            validResult.ShouldNotBeNull();
            (unValidResult as NotFoundObjectResult).ShouldNotBeNull();
            (unValidResult as NotFoundObjectResult).StatusCode.ShouldBe(StatusCodes.Status404NotFound);
        }

        [Test]
        public async Task CreateNewApi_newApiRequest_ReturnCreatedApi()
        {
            //Arrange
            await using var context = GetConfigurationFakeContext("CreateNewApi");
            var apiController = GetFakeApiController(context);

            var newApiRequest = new CreateApiRequest
            {
                ApiNameToCreate = "newApi"
            };

            var notValidNewApiRequest = new CreateApiRequest
            {
                ApiNameToCreate =ApiList.First().Name
            };

            //Act
            var validResult = await apiController.CreateNewApi(newApiRequest, CancellationToken.None);
            var unValidResult = await apiController.CreateNewApi(notValidNewApiRequest, CancellationToken.None);

            // Assert
            validResult.ShouldNotBeNull();
            (validResult as CreatedAtRouteResult).ShouldNotBeNull();
            (validResult as CreatedAtRouteResult).StatusCode.ShouldBe(StatusCodes.Status201Created);
            (validResult as CreatedAtRouteResult).Value.ShouldBeOfType(typeof(ApiResourceResponse));
            ((validResult as CreatedAtRouteResult).Value as ApiResourceResponse)?.ApiName.ShouldBe(newApiRequest.ApiNameToCreate);
            
            validResult.ShouldNotBeNull();
            (unValidResult as ConflictObjectResult).ShouldNotBeNull();
            (unValidResult as ConflictObjectResult).StatusCode.ShouldBe(StatusCodes.Status409Conflict);
        }

        [Test]
        public async Task DeleteApi_deleteApiRequest_ReturnCreatedApi()
        {
            //Arrange
            await using var context = GetConfigurationFakeContext("DeleteApi");
            var apiController = GetFakeApiController(context);

            var notValidDeleteApiRequest = new DeleteApiRequest
            {
                ApiToDelete = "newApi"
            };
            
            var deleteApiRequest = new DeleteApiRequest
            {
                ApiToDelete = ApiList.First().Name
            };

            var inUseApiDeleteRequest = new DeleteApiRequest
            {
                ApiToDelete = ScopeUsedByClient.First()
            };

            //Act
            var validResult = await apiController.DeleteApi(deleteApiRequest, CancellationToken.None);
            var unValidResult = await apiController.DeleteApi(notValidDeleteApiRequest, CancellationToken.None);
            var inUseApiResult = await apiController.DeleteApi(inUseApiDeleteRequest, CancellationToken.None);

            // Assert
            validResult.ShouldNotBeNull();
            (validResult as NoContentResult).ShouldNotBeNull();
            (validResult as NoContentResult).StatusCode.ShouldBe(StatusCodes.Status204NoContent);

            unValidResult.ShouldNotBeNull();
            (unValidResult as NotFoundObjectResult).ShouldNotBeNull();
            (unValidResult as NotFoundObjectResult).StatusCode.ShouldBe(StatusCodes.Status404NotFound);

            inUseApiResult.ShouldNotBeNull();
            (inUseApiResult as ConflictObjectResult).ShouldNotBeNull();
            (inUseApiResult as ConflictObjectResult).StatusCode.ShouldBe(StatusCodes.Status409Conflict);
        }

        private ApiController GetFakeApiController(IConfigurationDbContext context)
        {
            var logger = A.Fake<ILogger<ApiService>>();
            var clientLogger = A.Fake<ILogger<ClientStore>>();
            var apiControllerLogger = A.Fake<ILogger<ApiController>>();

            var apiService = new ApiService(new ApiRepository(context), logger, new ClientRepository(context, new ClientStore(context, clientLogger)));

            return new ApiController(apiControllerLogger, apiService);
        }
    }
}
