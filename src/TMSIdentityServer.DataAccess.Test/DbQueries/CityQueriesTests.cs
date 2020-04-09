using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Shouldly;
using TMSIdentityServer.DataAccess.DbQueries;
using TMSIdentityServer.Shared.Models.Entities;

namespace TMSIdentityServer.DataAccess.Test.DbQueries
{
    public class CityQueriesTests
    {
        private IQueryable<Prefecture> _prefecture;

        private IQueryable<City> _city;

        [SetUp]
        public void SetUp()
        {
            _prefecture = new List<Prefecture>
            {
                new Prefecture {PrefectureCode = 1, PrefectureName = "kanto"},
                new Prefecture {PrefectureCode = 2, PrefectureName = "ghalar"},
                new Prefecture {PrefectureCode = 3, PrefectureName = "fukuhoka"},
                new Prefecture {PrefectureCode = 4, PrefectureName = "izu"}
            }.AsQueryable();

            _city = new List<City>
            {
                new City {CityName = "kanagawa", CityCode = 1, Prefecture = _prefecture.First()},
                new City {CityName = "tokyo", CityCode = 2, Prefecture = _prefecture.First()},
                new City {CityName = "test", CityCode = 3, Prefecture = _prefecture.Single(p => p.PrefectureCode == 2)},
                new City {CityName = "chiba", CityCode = 4, Prefecture = _prefecture.Single(p => p.PrefectureCode == 3)},
                new City {CityName = "hokkaido", CityCode = 5, Prefecture = _prefecture.Single(p => p.PrefectureCode == 4)}
            }.AsQueryable();
        }

        [Test]
        public void ApiQueries_validName_ReturnApiWithThatName()
        {
            //Arrange
            var prefectureCode = _prefecture.First().PrefectureCode;

            //Act
            var response1 = _city.GetCitiesForPrefecture(prefectureCode).ToList();

            // Assert
            response1.ShouldNotBeNull();
            response1.Count.ShouldBe(_city.Count(p => p.Prefecture.PrefectureCode == prefectureCode));
        }
    }
}