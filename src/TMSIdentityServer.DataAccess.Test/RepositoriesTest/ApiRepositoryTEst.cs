using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using IdentityModel;
using IdentityServer4.EntityFramework.DbContexts;
using IdentityServer4.EntityFramework.Mappers;
using IdentityServer4.Models;
using NUnit.Framework;
using Shouldly;
using TMSIdentityServer.DataAccess.Repositories;

namespace TMSIdentityServer.DataAccess.Test.RepositoriesTest
{
    public class ApiRepositoryTest : BaseRepositoriesTest
    {
        [Test]
        public async Task GetApiList_NoInput_ReturnApiList()
        {
            //Arrange
            await using var context = GetConfigurationFakeContext("GetApiList");
            var apiRepository = GetFakeApiRepository(context);

            //Act
            var result = await apiRepository.GetApiList();

            // Assert
            result.IsOk.ShouldBe(true);
            result.Entity.Count().ShouldBe(ApiList.Count);
        }

        [Test]
        public async Task GetApisNameList_NoInput_ReturnApiNameList()
        {
            //Arrange
            await using var context = GetConfigurationFakeContext("GetApisName");
            var apiRepository = GetFakeApiRepository(context);

            //Act
            var result = await apiRepository.GetApisName(CancellationToken.None);

            // Assert
            result.IsOk.ShouldBe(true);
            result.Entity.Count().ShouldBe(ApiList.Count);
        }

        [Test]
        public async Task GetApiByName_ApiName_ReturnApi()
        {
            //Arrange
            await using var context = GetConfigurationFakeContext("GetApiByName");
            var apiRepository = GetFakeApiRepository(context);
            var validName = ApiList.First().Name;
            var noneValidName = "doNotExist";

            //Act
            var validResult = await apiRepository.GetApiByName(validName, CancellationToken.None);
            var noneValidResult = await apiRepository.GetApiByName(noneValidName, CancellationToken.None);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Entity.Name.ShouldBe(validName);

            noneValidResult.IsOk.ShouldBe(false);
            noneValidResult.IsNotFound.ShouldBe(true);
        }

        [Test]
        public async Task CreateApi_ApiToCreate_ReturnSuccess()
        {
            //Arrange
            await using var context = GetConfigurationFakeContext("CreateApi");
            var apiRepository = GetFakeApiRepository(context);
            var apiToCreate = new ApiResource("newApi", "newApi")
            {
                UserClaims = { JwtClaimTypes.Role }
            };

            //Act
            var validResult = await apiRepository.CreateApi(apiToCreate.ToEntity());
            var alreadyExiting = await apiRepository.CreateApi(ApiList.First());
            var noneValidResult = await apiRepository.CreateApi(null);

            // Assert
            validResult.IsOk.ShouldBe(true);

            alreadyExiting.IsOk.ShouldBe(false);
            alreadyExiting.IsError.ShouldBe(true);

            noneValidResult.IsOk.ShouldBe(false);
            noneValidResult.IsError.ShouldBe(true);
        }

        [Test]
        public async Task DeleteApi_ApiToDelete_ReturnSuccess()
        {
            //Arrange
            await using var context = GetConfigurationFakeContext("DeleteApi");
            var apiRepository = GetFakeApiRepository(context);
            var apiToDelete = ApiList.First();

            //Act
            var validResult = await apiRepository.DeleteApi(apiToDelete);
            var noneValidResult = await apiRepository.DeleteApi(null);

            // Assert
            validResult.IsOk.ShouldBe(true);

            noneValidResult.IsOk.ShouldBe(false);
            noneValidResult.IsError.ShouldBe(true);
        }

        private ApiRepository GetFakeApiRepository(ConfigurationDbContext context)
        {
            return new ApiRepository(context);
        }
    }
}
