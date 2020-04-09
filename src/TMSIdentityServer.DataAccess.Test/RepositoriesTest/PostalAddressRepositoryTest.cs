using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using Shouldly;
using TMSIdentityServer.DataAccess.Repositories;

namespace TMSIdentityServer.DataAccess.Test.RepositoriesTest
{
    public class PostalAddressRepositoryTest : BaseRepositoriesTest
    {
        [Test]
        public async Task GetAllPrefecture_NoInput_ReturnListOfPref()
        {
            //Arrange
            await using var context = GetPostalAddressContext("GetAllPrefecture");
            var cityPrefectureRepository = GetCityPrefectureRepository(context);

            //Act
            var result = await cityPrefectureRepository.GetAllPrefecture();

            // Assert
            result.IsOk.ShouldBe(true);
            result.Entity.Count().ShouldBe(PrefectureList.Count);
        }

        [Test]
        public async Task GetPrefectureByName_PrefName_ReturnPref()
        {
            //Arrange
            await using var context = GetPostalAddressContext("GetPrefectureByName");
            var cityPrefectureRepository = GetCityPrefectureRepository(context);
            var existingPrefName = PrefectureList.First().PrefectureName;
            var noneExistingPrefName = "doNotExist";

            //Act
            var validResult = cityPrefectureRepository.GetPrefectureByName(existingPrefName);
            var noneValidResult = cityPrefectureRepository.GetPrefectureByName(noneExistingPrefName);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Entity.PrefectureName.ShouldBe(existingPrefName);

            noneValidResult.IsOk.ShouldBe(false);
            noneValidResult.IsNotFound.ShouldBe(true);
        }

        [Test]
        public async Task GetAllCityForUserPrefecture_PrefCode_ReturnCityList()
        {
            //Arrange
            await using var context = GetPostalAddressContext("GetAllCityForUserPrefecture");
            var cityPrefectureRepository = GetCityPrefectureRepository(context);
            var existingPrefCode = PrefectureList.First().PrefectureCode;
            var noneExistingPrefCode = 98765432;

            //Act
            var validResult = await cityPrefectureRepository.GetAllCityForUserPrefecture(existingPrefCode);
            var noneValidResult = await cityPrefectureRepository.GetAllCityForUserPrefecture(noneExistingPrefCode);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Entity.Count().ShouldBe(CityList.Count(c => c.Prefecture.PrefectureCode == existingPrefCode));

            noneValidResult.IsOk.ShouldBe(false);
            noneValidResult.IsNotFound.ShouldBe(true);
        }

        private PostalAddressRepository GetCityPrefectureRepository(PostalAddressDbContext context)
        {
            return new PostalAddressRepository(context);
        }
    }
}
