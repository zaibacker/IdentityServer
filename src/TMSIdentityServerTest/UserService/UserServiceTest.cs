using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FakeItEasy;
using IdentityModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using Shouldly;
using TMSIdentityServer.DataAccess;
using TMSIdentityServer.DataAccess.Repositories;
using TMSIdentityServer.DataAccess.Repositories.Interfaces;
using TMSIdentityServer.DataAccess.ResultModel;
using TMSIdentityServer.Shared.Models.Configurations;
using TMSIdentityServer.Shared.Models.Entities;
using TMSIdentityServer.Shared.Models.StoredProcessResult;
using TMSIdentityServer.Shared.Models.WebApi.RequestObject;

namespace TMSIdentityServer.Services.Test.UserService
{
    public class UserServiceTest : BaseServiceTest
    {
        [Test]
        public async Task GetUserList_NoInput_ReturnListOfUsers()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetUserList");
            var userService = GetFakeUserService(context);

            //Act
            var result = await userService.GetUserList();

            // Assert
            result.IsOk.ShouldBe(true);
            result.Data.Count().ShouldBe(Users.Count);
        }

        [Test]
        public async Task GetUserById_userId_ReturnRelatedUser()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetUserById");
            var userService = GetFakeUserService(context);
            var validUserId = Users.First().Id;
            var notValidUserId = "doNotExist";

            //Act
            var validResult = await userService.GetUserById(validUserId);
            var notValidResult = await userService.GetUserById(notValidUserId);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Data.Id.ShouldBe(validUserId);

            notValidResult.IsOk.ShouldBe(false);
            notValidResult.IsNotFound.ShouldBe(true);
            notValidResult.ErrorMessage.Contains($"GetUserById, Couldn't find the user : [{notValidUserId}]").ShouldBe(true);
        }

        [Test]
        public async Task GetUserByName_userName_ReturnRelatedUser()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetUserByName");
            var userService = GetFakeUserService(context);
            var validUserId = Users.First().UserName;
            var notValidUserId = "doNotExist";

            //Act
            var validResult = await userService.GetUserByName(validUserId);
            var notValidResult = await userService.GetUserByName(notValidUserId);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Data.UserName.ShouldBe(validUserId);

            notValidResult.IsOk.ShouldBe(false);
            notValidResult.IsNotFound.ShouldBe(true);
            notValidResult.ErrorMessage.Contains($"GetUserByName, Couldn't find the user : [{notValidUserId}]").ShouldBe(true);
        }

        [Test]
        public async Task GetUserByEmail_userEmail_ReturnRelatedUser()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetUserByEmail");
            var userService = GetFakeUserService(context);
            var validUserId = Users.First().Email;
            var notValidUserId = "doNotExist";

            //Act
            var validResult = await userService.GetUserByEmail(validUserId);
            var notValidResult = await userService.GetUserByEmail(notValidUserId);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Data.Email.ShouldBe(validUserId);

            notValidResult.IsOk.ShouldBe(false);
            notValidResult.IsNotFound.ShouldBe(true);
            notValidResult.ErrorMessage.Contains($"GetUserByEmail, Couldn't find the user : [{notValidUserId}]").ShouldBe(true);
        }

        [Test]
        public async Task GetUserClaims_user_ReturnUserClaims()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetUserClaims");
            var userService = GetFakeUserService(context);
            var validUser = Users.First();

            //Act
            var validResult = await userService.GetUserClaims(validUser);
            var notValidResult = await userService.GetUserClaims(null);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Data.Count().ShouldBe(UserClaims.Count(x => x.UserId == validUser.Id));

            notValidResult.IsOk.ShouldBe(false);
            notValidResult.IsError.ShouldBe(true);
            notValidResult.Data.ShouldBeNull();
            notValidResult.ErrorMessage.Contains("Value cannot be null.").ShouldBe(true);
        }

        [Test]
        public async Task AddClaimToUser_desiredNewClaimValue_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("AddClaimToUser");
            var userService = GetFakeUserService(context);
            var validUser = Users.First();
            var newValidClaimValue = "Test";
            var newClaimType = JwtClaimTypes.GivenName;

            //Act
            var validResult = await userService.AddClaimToUser(validUser, newValidClaimValue, newClaimType);

            // Assert
            validResult.IsOk.ShouldBe(true);
        }

        [Test]
        public async Task UpdateUserRole_newRoles_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("UpdateUserRole");
            var userService = GetFakeUserService(context);
            var validUserName = Users.Last().UserName;
            var newRole = new List<string>
            {
                Roles.Last().Name
            };

            //Act
            var validResult = await userService.UpdateUserRole(validUserName, newRole);
            var nullUserResult = await userService.UpdateUserRole(null, newRole);

            // Assert
            validResult.IsOk.ShouldBe(true);

            nullUserResult.IsOk.ShouldBe(false);
            nullUserResult.IsError.ShouldBe(true);
            nullUserResult.ErrorMessage.Contains("We couldn't find this user, please contact the dev team").ShouldBe(true);
        }

        [Test]
        public async Task GetResetPasswordCode_userToMakeCodeFor_ReturnResetToken()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetResetPasswordCode");
            var userService = GetFakeUserService(context);
            var validUser = Users.First();

            //Act
            var validResult = await userService.GetResetPasswordCode(validUser);
            var nullUserResult = await userService.GetResetPasswordCode(null);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Data.ShouldNotBeNull();

            nullUserResult.IsOk.ShouldBe(false);
            nullUserResult.IsError.ShouldBe(true);
        }

        [Test]
        public async Task ResetUserPassword_userNewPasswordPlusResetCode_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("ResetUserPassword");
            var userService = GetFakeUserService(context);
            var validUser = Users.First();
            var newPassword = "rfdH45V";

            //Act
            var validResult = await userService.ResetUserPassword(validUser, string.Empty, newPassword);
            var nullUserResult = await userService.ResetUserPassword(null, string.Empty, newPassword);
            var nullPasswordResult = await userService.ResetUserPassword(validUser, string.Empty, string.Empty);

            // Assert
            validResult.IsOk.ShouldBe(true);

            nullUserResult.IsOk.ShouldBe(false);
            nullUserResult.IsError.ShouldBe(true);

            nullPasswordResult.IsOk.ShouldBe(false);
            nullPasswordResult.IsError.ShouldBe(true);
        }

        [Test]
        public async Task RegisterNewUser_newUser_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("RegisterNewUser");
            var userService = GetFakeUserService(context);
            var validUser = new ApplicationUser
            {
                UserName = "user4",
                Email = "user4@user4.net",
                PhoneNumber = "0000000000",
                GivenName = "unit",
                FamilyName = "test"
            };

            var alreadyExistingUser = Users.First();

            //Act
            var validResult = await userService.RegisterNewUser(validUser.UserName, validUser.Email, validUser.PhoneNumber,
                "bewPas12", validUser.GivenName, validUser.FamilyName, string.Empty, string.Empty);

            var alreadyExisting = await userService.RegisterNewUser(alreadyExistingUser.UserName, alreadyExistingUser.Email,
                alreadyExistingUser.PhoneNumber, "bewPas12", alreadyExistingUser.GivenName,
                alreadyExistingUser.FamilyName, string.Empty, string.Empty);

            var nullUserResult = await userService.RegisterNewUser(null, null,
                null, null, null, null, string.Empty, string.Empty);

            // Assert
            validResult.IsOk.ShouldBe(true);

            alreadyExisting.IsOk.ShouldBe(false);
            alreadyExisting.IsError.ShouldBe(true);

            nullUserResult.IsOk.ShouldBe(false);
            nullUserResult.IsError.ShouldBe(true);
        }

        [Test]
        public async Task GetUserEmailListByUserIds_listOfUserIds_ReturnListOfEmail()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetUserEmailListByUserIds");
            var userService = GetFakeUserService(context);
            var userIdList = new GetUserEmailListRequest
            {
                UserIds = Users.Select(u => u.Id).ToList()
            };

            //Act
            var validResult = await userService.GetUserEmailListByUserIds(userIdList);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Data.Results.Count.ShouldBe(userIdList.UserIds.Count);
        }

        [Test]
        public async Task GetUserInfosByUserId_userId_ReturnUserInfos()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetUserInfosByUserId");
            var userService = GetFakeUserService(context);
            var userId = Users.First().Id;

            //Act
            var validResult = await userService.GetUserInfosByUserId(userId);
            var nullIdResult = await userService.GetUserInfosByUserId(null);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Data.UserId.ShouldBe(userId);

            nullIdResult.IsOk.ShouldBe(false);
            nullIdResult.IsNotFound.ShouldBe(true);
        }

        [Test]
        public async Task SearchUser_valueToSearchOn_ReturnFoundUser()
        {
            //Arrange
            var userService = GetFakeUserServiceForStoredProcedure();

            var searchValues = new List<string>
            {
                Users.First().UserName,
                Users.Last().Email
            };

            //Act
            var validResult = await userService.SearchUser(searchValues, CancellationToken.None);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Data.TotalCount.ShouldBe(2);
        }

        [Test]
        public async Task GetAllUsers_none_ReturnAllUsers()
        {
            //Arrange
            var userService = GetFakeUserServiceForStoredProcedure();

            //Act
            var validResult = await userService.GetAllUsers(1, CancellationToken.None);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Data.TotalCount.ShouldBe(Users.Count);
        }

        [Test]
        public async Task GetEmailVerificationToken_userToProduceTokenFor_ReturnEmailToken()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetEmailVerificationToken");
            var userService = GetFakeUserService(context);
            var validUser = Users.First();

            //Act
            var validResult = await userService.GetEmailVerificationToken(validUser);
            var nullUserResult = await userService.GetEmailVerificationToken(null);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Data.ShouldNotBeNull();

            nullUserResult.IsOk.ShouldBe(false);
            nullUserResult.IsError.ShouldBe(true);
        }

        [Test]
        public async Task ConfirmUserEmail_userIdAndToken_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("ConfirmUserEmail");
            var userService = GetFakeUserService(context);
            var validUserId = Users.First().Id;

            //Act
            var validResult = await userService.ConfirmUserEmail(validUserId, string.Empty); // this token is generated and limited in time
            var nullUserResult = await userService.ConfirmUserEmail(null, string.Empty);

            // Assert
            validResult.IsOk.ShouldBe(true);

            nullUserResult.IsOk.ShouldBe(false);
            nullUserResult.IsError.ShouldBe(true);
        }

        [Test]
        public async Task ChangeUserEmail_userIdAndNewEmail_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("ChangeUserEmail");
            var userService = GetFakeUserService(context);
            var validUserId = Users.First().Id;
            var newEmail = "okEmail@email.mail";

            //Act
            var validResult = await userService.ChangeUserEmail(validUserId, newEmail);
            var nullUserResult = await userService.ChangeUserEmail(null, newEmail);
            var nullNewEmailResult = await userService.ChangeUserEmail(validUserId, string.Empty);

            // Assert
            validResult.IsOk.ShouldBe(true);

            nullUserResult.IsOk.ShouldBe(false);
            nullUserResult.IsNotFound.ShouldBe(true);

            nullNewEmailResult.IsOk.ShouldBe(false);
            nullNewEmailResult.IsError.ShouldBe(true);
        }

        [Test]
        public async Task ChangeUserInfos_newUserInfos_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("ChangeUserInfos");
            var userService = GetFakeUserService(context);
            var validUserId = Users.First().Id;
            var userInfosUpdate = new UpdateUserInfosRequest
            {
                GivenName = "updated"
            };

            //Act
            var validResult = await userService.ChangeUserInfos(validUserId, userInfosUpdate);
            var nullUserResult = await userService.ChangeUserInfos(null, userInfosUpdate);

            var updatedUser = await userService.GetUserById(validUserId);

            // Assert
            validResult.IsOk.ShouldBe(true);
            updatedUser.Data.GivenName.ShouldBe(userInfosUpdate.GivenName);

            nullUserResult.IsOk.ShouldBe(false);
            nullUserResult.IsNotFound.ShouldBe(true);
        }

        [Test]
        public async Task SendConfirmationEmail_userId_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("SendConfirmationEmail");
            var userService = GetFakeUserService(context);
            var validUserId = Users.First().UserName;
            var notValidUserId = "donot exist";
            var url = "mockedUrl";

            //Act
            var validResult = await userService.SendConfirmationEmail(validUserId, url);
            var notValidUserResult = await userService.SendConfirmationEmail(notValidUserId, url);
            var nullUserResult = await userService.SendConfirmationEmail(null, url);
            var notValidUrlResult = await userService.SendConfirmationEmail(validUserId, null);

            // Assert
            validResult.IsOk.ShouldBe(true);

            notValidUserResult.IsOk.ShouldBe(false);
            notValidUserResult.IsNotFound.ShouldBe(true);

            notValidUrlResult.IsOk.ShouldBe(false);
            notValidUrlResult.IsError.ShouldBe(true);

            nullUserResult.IsOk.ShouldBe(false);
            nullUserResult.IsNotFound.ShouldBe(false);
            nullUserResult.IsError.ShouldBe(true);
            nullUserResult.ErrorMessage.Contains("Value cannot be null.").ShouldBe(true);
        }

        [Test]
        public async Task RecordLastLoginDate_user_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("RecordLastLoginDate");
            var userService = GetFakeUserService(context);
            var validUser = Users.First();

            //Act
            var validResult = await userService.RecordLastLoginDate(validUser);

            // Assert
            validResult.IsOk.ShouldBe(true);
        }

        [Test]
        public async Task SoftDeleteUser_userId_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("SoftDeleteUser");
            var userService = GetFakeUserService(context);
            var validUserId = Users.First().Id;

            //Act
            var validResult = await userService.SoftDeleteUser(validUserId);

            var userAfterDelete = await userService.GetUserById(validUserId);

            // Assert
            validResult.IsOk.ShouldBe(true);

            userAfterDelete.IsOk.ShouldBe(true);
            userAfterDelete.Data.UserName.Contains("Deleted").ShouldBe(true);
        }

        [Test]
        public async Task DisableUser_userId_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("DisableUser");
            var userService = GetFakeUserService(context);
            var validUserId = Users.First().Id;

            //Act
            var validResult = await userService.DisableUser(validUserId);

            var userAfterUpdate = await userService.GetUserById(validUserId);

            // Assert
            validResult.IsOk.ShouldBe(true);

            userAfterUpdate.IsOk.ShouldBe(true);
            userAfterUpdate.Data.IsEnable.ShouldBe(false);
        }

        [Test]
        public async Task EnableUser_userId_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("EnableUser");
            var userService = GetFakeUserService(context);
            var validUserId = Users.First().Id;

            //Act
            var validResult = await userService.EnableUser(validUserId);

            var userAfterUpdate = await userService.GetUserById(validUserId);

            // Assert
            validResult.IsOk.ShouldBe(true);

            userAfterUpdate.IsOk.ShouldBe(true);
            userAfterUpdate.Data.IsEnable.ShouldBe(true);
        }

        [Test]
        public async Task GetUserRoles_user_ReturnUserRolesList()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetUserRoles");
            var userService = GetFakeUserService(context);
            var validUser = Users.First();

            //Act
            var validResult = await userService.GetUserRoles(validUser);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Data.Count.ShouldBe(UserRoles.Count(x => x.UserId == validUser.Id));
        }

        [Test]
        public async Task AddToRoles_userIdAndListOfRoles_ReturnUserRolesList()
        {
            //Arrange
            await using var context = GetFakeUserContext("AddToRoles");
            var userService = GetFakeUserService(context);
            var validUserId = Users.Last().Id;
            var roleList = Roles.Select(r => r.Name).ToList();

            //Act
            var validResult = await userService.AddToRoles(validUserId, roleList);
            var nullUserIdResult = await userService.AddToRoles(null, roleList);
            var notExistingRoleResult = await userService.AddToRoles(validUserId, new List<string>
            {
                "nonexistent"
            });

            // Assert
            validResult.IsOk.ShouldBe(true);

            nullUserIdResult.IsOk.ShouldBe(false);
            nullUserIdResult.IsNotFound.ShouldBe(true);

            notExistingRoleResult.IsOk.ShouldBe(false);
            notExistingRoleResult.IsError.ShouldBe(true);
        }

        [Test]
        public async Task RemoveFromRoles_userIdAndListOfRoles_ReturnUserRolesList()
        {
            //Arrange
            await using var context = GetFakeUserContext("RemoveFromRoles");
            var userService = GetFakeUserService(context);
            var validUserId = Users.First().Id;
            var roleList = new List<string>
            {
                Roles.First().Name
            };

            //Act
            var validResult = await userService.RemoveFromRoles(validUserId, roleList);
            var nullUserIdResult = await userService.RemoveFromRoles(null, roleList);


            // Assert
            validResult.IsOk.ShouldBe(true);

            nullUserIdResult.IsOk.ShouldBe(false);
            nullUserIdResult.IsNotFound.ShouldBe(true);
        }

        [Test]
        public async Task UpdateUserEmailAndGetCode_userId_ReturnUpdateUserEmailResponse()
        {
            //Arrange
            await using var context = GetFakeUserContext("UpdateUserEmailAndGetCode");
            var userService = GetFakeUserService(context);
            var validUserId = Users.First().Id;
            var newEmail = "new@email.test";
            var alreadyInUserEmail = Users.Last().Email;

            //Act
            var validResult = await userService.UpdateUserEmailAndGetCode(validUserId, newEmail);
            var alreadyInUserEmailResult = await userService.UpdateUserEmailAndGetCode(validUserId, alreadyInUserEmail);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Data.UserName.ShouldBe(newEmail);
            validResult.Data.Code.ShouldNotBeNull();

            alreadyInUserEmailResult.IsOk.ShouldBe(false);
            alreadyInUserEmailResult.IsConflict.ShouldBe(true);
            alreadyInUserEmailResult.ErrorMessage.ShouldBe($"the email [{alreadyInUserEmail}] is already in use");
        }

        [Test]
        public async Task UpdateUserEmailAndGetCode_noUserId_ReturnUpdateUserEmailResponse()
        {
            //Arrange
            await using var context = GetFakeUserContext("UpdateUserEmailAndGetCodenoUserId");
            var userService = GetFakeUserService(context);
            var newEmail = "new@email.test";
            var alreadyInUserEmail = Users.Last().Email;

            //Act
            var nullUserIdResult = await userService.UpdateUserEmailAndGetCode(null, newEmail);
            var nullUserIdAndAlreadyInUserEmailResult = await userService.UpdateUserEmailAndGetCode(null, alreadyInUserEmail);

            // Assert
            nullUserIdResult.IsOk.ShouldBe(false);
            nullUserIdResult.IsNotFound.ShouldBe(true);

            nullUserIdAndAlreadyInUserEmailResult.IsOk.ShouldBe(false);
            nullUserIdAndAlreadyInUserEmailResult.IsNotFound.ShouldBe(false);
            nullUserIdAndAlreadyInUserEmailResult.IsConflict.ShouldBe(true);
            nullUserIdAndAlreadyInUserEmailResult.ErrorMessage.ShouldBe($"the email [{alreadyInUserEmail}] is already in use");
        }

        [Test]
        public async Task GetUserConfirmationEmailToken_userId_ReturnUserConfirmationEmailTokenResponse()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetUserConfirmationEmailToken");
            var userService = GetFakeUserService(context);
            var validUserId = Users.First().Id;

            //Act
            var validResult = await userService.GetUserConfirmationEmailToken(validUserId);
            var nullUserIdResult = await userService.GetUserConfirmationEmailToken(null);


            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Data.UserName.ShouldBe(Users.First().UserName);
            validResult.Data.Code.ShouldNotBeNull();

            nullUserIdResult.IsOk.ShouldBe(false);
            nullUserIdResult.IsNotFound.ShouldBe(true);
        }

        [Test]
        public async Task GetUserResetPasswordToken_userId_ReturnResetPasswordResponse()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetUserResetPasswordToken");
            var userService = GetFakeUserService(context);
            var validUserId = Users.First().Id;

            //Act
            var validResult = await userService.GetUserResetPasswordToken(validUserId);
            var nullUserIdResult = await userService.GetUserResetPasswordToken(null);


            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Data.UserName.ShouldBe(Users.First().UserName);
            validResult.Data.Code.ShouldNotBeNull();

            nullUserIdResult.IsOk.ShouldBe(false);
            nullUserIdResult.IsNotFound.ShouldBe(true);
        }

        private Services.UserService.UserService GetFakeUserService(ApplicationDbContext context)
        {
            var logger = A.Fake<ILogger<Services.UserService.UserService>>();
            var email = A.Fake<EmailService.IEmailService>();

            A.CallTo(() => email.SendEmailAsync(A<string>.That.IsNotNull(),
                A<string>.That.IsNotNull(),
                A<string>.That.IsNotNull(),
                A<string>.That.IsNotNull())).Returns(ServiceResultNoData.Ok());

            A.CallTo(() => email.SendEmailAsync(A<string>.That.IsNotNull(),
                A<string>.That.IsNotNull(),
                A<string>.That.IsNotNull(),
                A<string>.That.IsNull())).Returns(ServiceResultNoData.Error("url cannot be null"));

            var userManagerFake = TestUserManager(new UserStore<ApplicationUser>(context));

            return new Services.UserService.UserService(
                new UserRepository(userManagerFake, context),
                logger,
                email,
                new SendGridConfig
                {
                    ConfirmEmailToken = "lorem ipsum"
                });
        }
        
        private Services.UserService.UserService GetFakeUserServiceForStoredProcedure()
        {
            var logger = A.Fake<ILogger<Services.UserService.UserService>>();
            var email = A.Fake<EmailService.IEmailService>();
            var userRepository = A.Fake<IUserRepository>();

            Users = new List<ApplicationUser>
            {
                new ApplicationUser
                {
                    Id = "1",
                    UserName = "user1@user1.net", NormalizedUserName = "user1@user1.net".ToUpper(),
                    Email = "user1@user1.net", NormalizedEmail = "user1@user1.net".ToUpper(),
                    EmailConfirmed = false,
                    PhoneNumber = "0000000000", IsEnable = true,
                    PasswordHash = "originalPassword", LockoutEnabled = true
                },
                new ApplicationUser
                {
                    Id = "2",
                    UserName = "user2@user2.net", NormalizedUserName = "user2@user2.net".ToUpper(),
                    Email = "user2@user2.net",  NormalizedEmail = "user2@user2.net".ToUpper(),
                    EmailConfirmed = false,
                    PhoneNumber = "0000000000", IsEnable = true,
                    PasswordHash = "originalPassword", LockoutEnabled = true
                },
                new ApplicationUser
                {
                    Id = "3",
                    UserName = "user3@user3.net", NormalizedUserName = "user3@user3.net".ToUpper(),
                    Email = "user3@user3.net", NormalizedEmail = "user3@user3.net".ToUpper(),
                    EmailConfirmed = false,
                    PhoneNumber = "0000000000", IsEnable = true,
                    PasswordHash = "originalPassword", LockoutEnabled = true
                }
            };

            Roles = new List<IdentityRole>
            {
                new IdentityRole
                {
                    Name = "Customer",
                    NormalizedName = "Customer".ToUpper(),
                    Id = "1"
                },
                new IdentityRole
                {
                    Name = "Tester",
                    NormalizedName = "Tester".ToUpper(),
                    Id = "2"
                }
            };

            UserRoles = new List<IdentityUserRole<string>>
            {
                new IdentityUserRole<string>
                {
                    UserId = "1",
                    RoleId = "1"
                },
                new IdentityUserRole<string>
                {
                    UserId = "1",
                    RoleId = "2"
                },
                new IdentityUserRole<string>
                {
                    UserId = "2",
                    RoleId = "1"
                },
                new IdentityUserRole<string>
                {
                    UserId = "3",
                    RoleId = "1"
                }
            };

            var userList = Users.Select(u => new SearchUserResult
            {
                UserName = u.UserName,
                Id = u.Id,
                Email = u.Email,
                GivenName = u.GivenName,
                FamilyName = u.FamilyName,
                PhoneNumber = u.PhoneNumber,
                RegistrationDate = u.RegistrationDate,
                UserRoles = Roles.First().Name
            }).ToList();

            var searchValues = new List<string>
            {
                Users.First().UserName,
                Users.Last().Email
            };

            A.CallTo(() => userRepository.GetAllUsers(A<CancellationToken>.Ignored))
                .Returns(RepertoryResult<IEnumerable<SearchUserResult>>.Ok(userList));

            A.CallTo(() => userRepository.SearchUserByValue(A<List<string>>.Ignored, A<CancellationToken>.Ignored))
                .Returns(RepertoryResult<IEnumerable<SearchUserResult>>.Ok(userList
                    .Where(x => searchValues.Any(x.DoContains)).ToList()));

            return new Services.UserService.UserService(
                userRepository,
                logger,
                email,
                new SendGridConfig
                {
                    ConfirmEmailToken = "lorem ipsum"
                });
        }
    }
}
