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
using TMSIdentityServer.Shared.Models.WebApi.RequestObject;
using TMSIdentityServer.Web.Api.Admin;

namespace TMSIdentityServer.Web.Test.Api.Admin
{
    public class UserUpdateControllerTest : BaseControllerTest
    {
        [Test]
        public async Task CleanUserInfos_userId_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("CleanUserInfos");
            var userUpdateController = GetFakeUserUpdateController(context);
            var validUserId = Users.First().Id;
            var noneValidUserId = "noneExistent";

            //Act
            var validResult = await userUpdateController.CleanUserInfos(validUserId);
            var noneValidResult = await userUpdateController.CleanUserInfos(noneValidUserId);

            // Assert
            validResult.ShouldNotBeNull();
            (validResult as NoContentResult).ShouldNotBeNull();
            (validResult as NoContentResult).StatusCode.ShouldBe(StatusCodes.Status204NoContent);

            noneValidResult.ShouldNotBeNull();
            (noneValidResult as NotFoundObjectResult).ShouldNotBeNull();
            (noneValidResult as NotFoundObjectResult).StatusCode.ShouldBe(StatusCodes.Status404NotFound);
        }

        [Test]
        public async Task AdminDisableUser_userId_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("AdminDisableUser");
            var userUpdateController = GetFakeUserUpdateController(context);
            var validUserId = Users.First().Id;
            var noneValidUserId = "noneExistent";

            //Act
            var validResult = await userUpdateController.AdminDisableUser(validUserId);
            var noneValidResult = await userUpdateController.AdminDisableUser(noneValidUserId);

            // Assert
            validResult.ShouldNotBeNull();
            (validResult as NoContentResult).ShouldNotBeNull();
            (validResult as NoContentResult).StatusCode.ShouldBe(StatusCodes.Status204NoContent);

            noneValidResult.ShouldNotBeNull();
            (noneValidResult as NotFoundObjectResult).ShouldNotBeNull();
            (noneValidResult as NotFoundObjectResult).StatusCode.ShouldBe(StatusCodes.Status404NotFound);
        }

        [Test]
        public async Task AdminEnableUser_userId_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("AdminEnableUser");
            var userUpdateController = GetFakeUserUpdateController(context);
            var validUserId = Users.First().Id;
            var noneValidUserId = "noneExistent";

            //Act
            var validResult = await userUpdateController.AdminEnableUser(validUserId);
            var noneValidResult = await userUpdateController.AdminEnableUser(noneValidUserId);

            // Assert
            validResult.ShouldNotBeNull();
            (validResult as NoContentResult).ShouldNotBeNull();
            (validResult as NoContentResult).StatusCode.ShouldBe(StatusCodes.Status204NoContent);

            noneValidResult.ShouldNotBeNull();
            (noneValidResult as NotFoundObjectResult).ShouldNotBeNull();
            (noneValidResult as NotFoundObjectResult).StatusCode.ShouldBe(StatusCodes.Status404NotFound);
        }

        [Test]
        public async Task AdminAddUserToRoles_userIdAndDesiredRoles_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("AdminAddUserToRoles");
            var userUpdateController = GetFakeUserUpdateController(context);
            var validUserId = Users.First().Id;
            
            var validRequest = new AddUserToRolesRequest
            {
                RolesToAddTo = Roles.Where(x =>
                        UserRoles.Where(ur => ur.UserId == validUserId)
                            .Select(ur => ur.RoleId)
                            .Contains(x.Id) == false)
                    .Select(r => r.Name)
                    .ToList()
            };

            var noneValidUserId = "noneExistent";

            //Act
            var validResult = await userUpdateController.AdminAddUserToRoles(validUserId, validRequest);
            var noneValidResult = await userUpdateController.AdminAddUserToRoles(noneValidUserId, validRequest);

            // Assert
            validResult.ShouldNotBeNull();
            (validResult as NoContentResult).ShouldNotBeNull();
            (validResult as NoContentResult).StatusCode.ShouldBe(StatusCodes.Status204NoContent);

            noneValidResult.ShouldNotBeNull();
            (noneValidResult as NotFoundObjectResult).ShouldNotBeNull();
            (noneValidResult as NotFoundObjectResult).StatusCode.ShouldBe(StatusCodes.Status404NotFound);
        }

        [Test]
        public async Task AdminRemoveUserFromRoles_userIdAndDesiredRoles_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("AdminRemoveUserFromRoles");
            var userUpdateController = GetFakeUserUpdateController(context);
            var validUserId = Users.First().Id;

            var validRequest = new RemoveUserFromRolesRequest
            {
                RolesToRemoveFrom = Roles.Where(x => x.Id ==
                            UserRoles.First(ur => ur.UserId == validUserId).RoleId)
                    .Select(r => r.Name)
                    .ToList()
            };

            var noneRequest = new RemoveUserFromRolesRequest
            {
                RolesToRemoveFrom = Roles.Where(x =>
                        UserRoles.Where(ur => ur.UserId == validUserId)
                            .Select(ur => ur.RoleId)
                            .Contains(x.Id))
                    .Select(r => r.Name)
                    .ToList()
            };

            var noneValidUserId = "noneExistent";

            //Act
            var validResult = await userUpdateController.AdminRemoveUserFromRoles(validUserId, validRequest);
            var conflictResult = await userUpdateController.AdminRemoveUserFromRoles(validUserId, noneRequest);
            var noneValidResult = await userUpdateController.AdminRemoveUserFromRoles(noneValidUserId, validRequest);

            // Assert
            validResult.ShouldNotBeNull();
            (validResult as NoContentResult).ShouldNotBeNull();
            (validResult as NoContentResult).StatusCode.ShouldBe(StatusCodes.Status204NoContent);

            conflictResult.ShouldNotBeNull();
            (conflictResult as ConflictObjectResult).ShouldNotBeNull();
            (conflictResult as ConflictObjectResult).StatusCode.ShouldBe(StatusCodes.Status409Conflict);

            noneValidResult.ShouldNotBeNull();
            (noneValidResult as NotFoundObjectResult).ShouldNotBeNull();
            (noneValidResult as NotFoundObjectResult).StatusCode.ShouldBe(StatusCodes.Status404NotFound);
        }


        private UserUpdateController GetFakeUserUpdateController(ApplicationDbContext context)
        {
            var userUpdateControllerLogger = A.Fake<ILogger<UserUpdateController>>();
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

            return new UserUpdateController(userUpdateControllerLogger,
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
