using System.Collections.Generic;
using System.Linq;
using IdentityServer4.EntityFramework.Entities;
using NUnit.Framework;
using Shouldly;
using TMSIdentityServer.DataAccess.DbQueries;

namespace TMSIdentityServer.DataAccess.Test.DbQueries
{
    public class ApiQueriesTests
    {
        private IQueryable<ApiResource> _apis;

        [SetUp]
        public void SetUp()
        {
            _apis = new List<ApiResource>
            {
                new ApiResource {Name = "test"},
                new ApiResource {Name = "test2"},
                new ApiResource {Name = "test3"},
                new ApiResource {Name = "test4"}
            }.AsQueryable();
        }

        [Test]
        public void ApiQueries_validName_ReturnApiWithThatName()
        {
            //Arrange
            var apiName = "test2";

            //Act
            var response1 = _apis.GetApiByName(apiName).SingleOrDefault();

            // Assert
            response1.ShouldNotBeNull();
            response1.ShouldBe(_apis.Single(x => x.Name == apiName));
        }

        [Test]
        public void GetApiNameList_noInput_ReturnApiNameList()
        {
            //Arrange

            //Act
            var response1 = _apis.GetApiNameList().ToList();

            // Assert
            response1.ShouldNotBeNull();
            response1.Count.ShouldBe(_apis.Count());
        }
    }
}