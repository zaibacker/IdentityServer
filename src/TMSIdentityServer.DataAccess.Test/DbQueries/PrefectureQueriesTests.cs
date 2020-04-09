using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Shouldly;
using TMSIdentityServer.DataAccess.DbQueries;
using TMSIdentityServer.Shared.Models.Entities;

namespace TMSIdentityServer.DataAccess.Test.DbQueries
{
    public class PrefectureQueriesTests
    {
        private IQueryable<Prefecture> _prefecture;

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
        }

        [Test]
        public void ApiQueries_validName_ReturnApiWithThatName()
        {
            //Arrange
            var prefectureName = _prefecture.First().PrefectureName;

            //Act
            var response1 = _prefecture.GetPrefectureByName(prefectureName);

            // Assert
            response1.ShouldNotBeNull();
            response1.ShouldBe(_prefecture.Single(p => p.PrefectureName == prefectureName));
        }
    }
}