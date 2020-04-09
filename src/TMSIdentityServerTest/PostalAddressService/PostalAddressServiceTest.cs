using System.Linq;
using System.Threading.Tasks;
using FakeItEasy;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using Shouldly;
using TMSIdentityServer.DataAccess;
using TMSIdentityServer.DataAccess.Repositories;

namespace TMSIdentityServer.Services.Test.PostalAddressService
{
    public class PostalAddressServiceTest : BaseServiceTest
    {
        [Test]
        public async Task GetAllPrefecture_NoInput_ReturnListOfPrefectures()
        {
            //Arrange
            await using var context = GetFakePostalMailContext("GetAllPrefecture");
            var postalService = GetFakePostalAddressService(context);

            //Act
            var result = await postalService.GetAllPrefecture();

            // Assert
            result.IsOk.ShouldBe(true);
            result.Data.Count().ShouldBe(Prefecture.Count);
        }

        [Test]
        public async Task GetCityPerPrefecture_PrefectureName_ReturnListOfCityForPrefecture()
        {
            //Arrange
            await using var context = GetFakePostalMailContext("GetCityPerPrefecture");
            var postalService = GetFakePostalAddressService(context);
            var prefectureName = Prefecture.First().PrefectureName;
            var unknownPrefectureName = "doNotExist";

            //Act
            var result = await postalService.GetCityPerPrefecture(prefectureName);
            var failedResult = await postalService.GetCityPerPrefecture(unknownPrefectureName);

            // Assert
            result.IsOk.ShouldBe(true);
            result.Data.Count().ShouldBe(City.Count(c => c.Prefecture.PrefectureName == prefectureName));

            failedResult.IsError.ShouldBe(true);
        }

        private Services.PostalAddressService.PostalAddressService GetFakePostalAddressService(PostalAddressDbContext context)
        {
            var postalAddressServiceFakeLogger = A.Fake<ILogger<Services.PostalAddressService.PostalAddressService>>();

            return new Services.PostalAddressService.PostalAddressService(
                new PostalAddressRepository(context), postalAddressServiceFakeLogger);
        }
    }
}
