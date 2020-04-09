using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FakeItEasy;
using IdentityServer4.EntityFramework.Interfaces;
using IdentityServer4.EntityFramework.Stores;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using Shouldly;
using TMSIdentityServer.DataAccess.Repositories;

namespace TMSIdentityServer.Services.Test.ApiService
{
    public class ApiServiceTest : BaseServiceTest
    {
        [Test]
        public async Task GetApiList_NoInput_ReturnApiList()
        {
            //Arrange
            await using var context = GetFakeConfigContextContext("GetApiList");
            var apiService = GetFakeApiService(context);

            //Act
            var result = await apiService.GetApiList();

            // Assert
            result.IsOk.ShouldBe(true);
            result.Data.Count().ShouldBe(ApiList.Count);
        }

        [Test]
        public async Task GetApisName_NoInput_ReturnListOfApiName()
        {
            //Arrange
            await using var context = GetFakeConfigContextContext("GetApisName");
            var apiService = GetFakeApiService(context);

            //Act
            var result = await apiService.GetApisNameList(CancellationToken.None);

            // Assert
            result.IsOk.ShouldBe(true);
            result.Data.Count().ShouldBe(ApiList.Count);
        }

        [Test]
        public async Task GetApiByName_GiveName_ReturnApiName()
        {
            //Arrange
            var goodName = ApiList.Select(x => x.Name).First();
            var badName = "BadName";
            await using var context = GetFakeConfigContextContext("GetApiByName");
            var apiService = GetFakeApiService(context);

            //Act
            var goodNameResult = await apiService.GetApiByName(goodName, CancellationToken.None);
            var badNameResult = await apiService.GetApiByName(badName, CancellationToken.None);

            // Assert
            goodNameResult.IsOk.ShouldBe(true);
            goodNameResult.IsNotFound.ShouldBe(false);
            goodNameResult.Data.ApiName.ShouldBe(goodName);
            badNameResult.IsOk.ShouldBe(false);
            badNameResult.IsNotFound.ShouldBe(true);
        }

        [Test]
        public async Task CreateNewApi_DesiredName_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeConfigContextContext("CreateNewApi");
            var apiService = GetFakeApiService(context);
            var apiName = "TestApi6";
            var existingName = ApiList.First().Name;

            //Act
            var tryCreateExistingApi = await apiService.CreateNewApi(existingName, existingName, CancellationToken.None);

            var createApiResult = await apiService.CreateNewApi(apiName, apiName, CancellationToken.None);
            var getCreateApiResult = await apiService.GetApiByName(apiName, CancellationToken.None);

            // Assert
            tryCreateExistingApi.IsOk.ShouldBe(false);
            tryCreateExistingApi.IsConflict.ShouldBe(true);

            createApiResult.IsOk.ShouldBe(true);
            createApiResult.IsNotFound.ShouldBe(false);
            createApiResult.IsError.ShouldBe(false);

            getCreateApiResult.IsOk.ShouldBe(true);
            getCreateApiResult.Data.ApiName.ShouldBe(apiName);
        }

        [Test]
        public async Task DeleteApiByName_GiveScope_ReturnSuccess()
        {
            //Arrange
            var usedScopeName = "TestApi5";
            var notUsedScopeName = "TestApi3";
            await using var context = GetFakeConfigContextContext("DeleteApiByName");
            var apiService = GetFakeApiService(context);

            //Act
            var tryDeleteUsedScope = await apiService.DeleteApiByName(usedScopeName, CancellationToken.None);
            var tryDeleteNotUsedScope = await apiService.DeleteApiByName(notUsedScopeName, CancellationToken.None);
            var getNotDeletedApiResult = await apiService.GetApiByName(usedScopeName, CancellationToken.None);
            var getDeletedApiResult = await apiService.GetApiByName(notUsedScopeName, CancellationToken.None);

            // Assert
            tryDeleteUsedScope.IsOk.ShouldBe(false);
            tryDeleteUsedScope.IsNotFound.ShouldBe(false);
            tryDeleteUsedScope.IsConflict.ShouldBe(true);
            tryDeleteUsedScope.IsError.ShouldBe(false);

            tryDeleteNotUsedScope.IsOk.ShouldBe(true);
            tryDeleteNotUsedScope.IsNotFound.ShouldBe(false);
            tryDeleteNotUsedScope.IsConflict.ShouldBe(false);
            tryDeleteNotUsedScope.IsError.ShouldBe(false);

            getNotDeletedApiResult.IsOk.ShouldBe(true);
            getNotDeletedApiResult.IsNotFound.ShouldBe(false);

            getDeletedApiResult.IsOk.ShouldBe(false);
            getDeletedApiResult.IsNotFound.ShouldBe(true);
        }
        private Services.ApiService.ApiService GetFakeApiService(IConfigurationDbContext context)
        {
            var logger = A.Fake<ILogger<Services.ApiService.ApiService>>();
            var clientLogger = A.Fake<ILogger<ClientStore>>();

            return new Services.ApiService.ApiService(new ApiRepository(context), logger, new ClientRepository(context, new ClientStore(context, clientLogger)));
        }
    }
}
