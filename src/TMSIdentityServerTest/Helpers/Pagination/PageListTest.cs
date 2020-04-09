using System.Collections.Generic;
using NUnit.Framework;
using Shouldly;
using TMSIdentityServer.Services.Helpers.Pagination;
using TMSIdentityServer.Shared;

namespace TMSIdentityServer.Services.Test.Helpers.Pagination
{
    public class PageListTest
    {
        [Test]
        public void PagedListCreation_GivenListOfUser_ReturnCorrectPagination()
        {
            //Arrange
            var listToTest = new List<string>
            {
                "one",
                "two",
                "three",
                "four", 
                "five"
            };

            var pageNumber = 1;

            //Act
            var response = PagedList<string>.Create(listToTest, pageNumber, ConstantValues.UserPerPage, ConstantValues.UserPageUrl);

            // Assert
            response.CurrentPage.ShouldBe(1);
            response.HasNext.ShouldBeFalse();
            response.HasPrevious.ShouldBeFalse();
            response.TotalPages.ShouldBe(1);
            response.TotalCount.ShouldBe(5);
            response.PageSize.ShouldBe(ConstantValues.UserPerPage);
            response.FirstPage.ShouldBe(ConstantValues.UserPageUrl + "1");
        }
    }
}
