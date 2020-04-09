using System.Linq;
using System.Threading.Tasks;
using FakeItEasy;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using Shouldly;
using TMSIdentityServer.DataAccess;
using TMSIdentityServer.DataAccess.Repositories;
using TMSIdentityServer.Services;
using TMSIdentityServer.Services.EmailService;
using TMSIdentityServer.Services.UserService;
using TMSIdentityServer.Shared.Models.Configurations;
using TMSIdentityServer.Shared.Models.Entities;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;
using TMSIdentityServer.Web.Api.Admin;

namespace TMSIdentityServer.Web.Test.Api.Admin
{
    public class UserInfosControllerTest : BaseControllerTest
    {
        [Test]
        public async Task GetUserInfosAsync_userId_ReturnUserInfos()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetUserInfosAsync");
            var userController = GetFakeUserController(context);
            var validUserId = Users.First().Id;
            var noneValidUserId = "noneExistent";

            //Act
            var validResult = await userController.GetUserInfosAsync(validUserId);
            var noneValidResult = await userController.GetUserInfosAsync(noneValidUserId);

            // Assert
            validResult.ShouldNotBeNull();
            (validResult as OkObjectResult).ShouldNotBeNull();
            (validResult as OkObjectResult).StatusCode.ShouldBe(StatusCodes.Status200OK);
            (validResult as OkObjectResult).Value.ShouldBeOfType(typeof(UserInfos));
            ((validResult as OkObjectResult).Value as UserInfos)?.UserName.ShouldBe(Users.First().UserName);

            noneValidResult.ShouldNotBeNull();
            (noneValidResult as NotFoundObjectResult).ShouldNotBeNull();
            (noneValidResult as NotFoundObjectResult).StatusCode.ShouldBe(StatusCodes.Status404NotFound);
        }

        private UserInfosController GetFakeUserController(ApplicationDbContext context)
        {
            var userInfosControllerLogger = A.Fake<ILogger<UserInfosController>>();
            var userServiceLogger = A.Fake<ILogger<UserService>>();
            var email = A.Fake<IEmailService>();

            A.CallTo(() => email.SendEmailAsync(A<string>.That.IsNotNull(),
                A<string>.That.IsNotNull(),
                A<string>.That.IsNotNull(),
                A<string>.That.IsNotNull())).Returns(ServiceResultNoData.Ok());

            A.CallTo(() => email.SendEmailAsync(A<string>.That.IsNotNull(),
                A<string>.That.IsNotNull(),
                A<string>.That.IsNotNull(),
                A<string>.That.IsNull())).Returns(ServiceResultNoData.Error("url cannot be null"));

            var userManagerFake = TestUserManager(new UserStore<ApplicationUser>(context));

            return new UserInfosController(userInfosControllerLogger,
                new UserService(
                    new UserRepository(userManagerFake, context),
                    userServiceLogger,
                    email,
                    new SendGridConfig
                    {
                        ConfirmEmailToken = "ConfirmEmailToken"
                    }));
        }
    }
}
