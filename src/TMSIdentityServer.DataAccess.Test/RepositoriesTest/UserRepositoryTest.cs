using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using IdentityModel;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using NUnit.Framework;
using Shouldly;
using TMSIdentityServer.DataAccess.Repositories;
using TMSIdentityServer.Shared.Models.Entities;

namespace TMSIdentityServer.DataAccess.Test.RepositoriesTest
{
    public class UserRepositoryTest : BaseRepositoriesTest
    {
        [Test]
        public async Task GetUserList_NoInput_ReturnListOfUsers()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetUserList");
            var userRepository = GetFakeUserRepository(context);

            //Act
            var result = await userRepository.GetUserList();

            // Assert
            result.IsOk.ShouldBe(true);
            result.Entity.Count().ShouldBe(Users.Count);
        }

        [Test]
        public async Task GetUserById_userId_ReturnRelatedUser()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetUserById");
            var userRepository = GetFakeUserRepository(context);
            var validUserId = Users.First().Id;
            var notValidUserId = "doNotExist";

            //Act
            var validResult = await userRepository.GetUserById(validUserId);
            var notValidResult = await userRepository.GetUserById(notValidUserId);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Entity.Id.ShouldBe(validUserId);

            notValidResult.IsOk.ShouldBe(false);
            notValidResult.IsNotFound.ShouldBe(true);
        }

        [Test]
        public async Task GetUserByName_userName_ReturnRelatedUser()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetUserByName");
            var userRepository = GetFakeUserRepository(context);
            var validUserId = Users.First().UserName;
            var notValidUserId = "doNotExist";

            //Act
            var validResult = await userRepository.GetUserByName(validUserId);
            var notValidResult = await userRepository.GetUserByName(notValidUserId);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Entity.UserName.ShouldBe(validUserId);

            notValidResult.IsOk.ShouldBe(false);
            notValidResult.IsNotFound.ShouldBe(true);
        }

        [Test]
        public async Task GetUserByEmail_userEmail_ReturnRelatedUser()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetUserByEmail");
            var userRepository = GetFakeUserRepository(context);
            var validUserId = Users.First().Email;
            var notValidUserId = "doNotExist";

            //Act
            var validResult = await userRepository.GetUserByEmail(validUserId);
            var notValidResult = await userRepository.GetUserByEmail(notValidUserId);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Entity.Email.ShouldBe(validUserId);

            notValidResult.IsOk.ShouldBe(false);
            notValidResult.IsNotFound.ShouldBe(true);
        }

        [Test]
        public async Task GetUserClaims_user_ReturnUserClaims()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetUserClaims");
            var userRepository = GetFakeUserRepository(context);
            var validUser = Users.First();

            //Act
            var validResult = await userRepository.GetUserClaims(validUser);
            var notValidResult = await userRepository.GetUserClaims(null);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Entity.Count().ShouldBe(UserClaims.Count(x => x.UserId == validUser.Id));

            notValidResult.IsOk.ShouldBe(false);
            notValidResult.IsError.ShouldBe(true);
            notValidResult.Entity.ShouldBeNull();
        }

        [Test]
        public async Task AddClaimToUser_desiredNewClaimValue_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("AddOrUpdateClaimToUser");
            var userRepository = GetFakeUserRepository(context);
            var validUser = Users.First();
            var newClaim = new Claim("Test", JwtClaimTypes.GivenName);

            //Act
            var validResult = await userRepository.AddOrUpdateClaimToUser(validUser, newClaim);

            // Assert
            validResult.IsOk.ShouldBe(true);
        }

        [Test]
        public async Task AddUserToRoles_newRoles_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("AddUserToRolesUpdateUserRole");
            var userRepository = GetFakeUserRepository(context);
            var validUser = Users.Last();
            var newRole = new List<string>
            {
                Roles.Last().Name
            };

            //Act
            var validResult = await userRepository.AddUserToRoles(validUser, newRole);
            var nullUserResult = await userRepository.AddUserToRoles(null, newRole);

            // Assert
            validResult.IsOk.ShouldBe(true);

            nullUserResult.IsOk.ShouldBe(false);
            nullUserResult.IsError.ShouldBe(true);
        }

        [Test]
        public async Task GetResetPasswordCode_userToMakeCodeFor_ReturnResetToken()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetResetPasswordCode");
            var userRepository = GetFakeUserRepository(context);
            var validUser = Users.First();

            //Act
            var validResult = await userRepository.GetResetPasswordCode(validUser);
            var nullUserResult = await userRepository.GetResetPasswordCode(null);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Entity.ShouldNotBeNull();

            nullUserResult.IsOk.ShouldBe(false);
            nullUserResult.IsError.ShouldBe(true);
        }

        [Test]
        public async Task ResetUserPassword_userNewPasswordPlusResetCode_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("ResetUserPassword");
            var userRepository = GetFakeUserRepository(context);
            var validUser = Users.First();
            var newPassword = "rfdH45V";

            //Act
            var validResult = await userRepository.ResetUserPassword(validUser, string.Empty, newPassword);
            var nullUserResult = await userRepository.ResetUserPassword(null, string.Empty, newPassword);
            var nullPasswordResult = await userRepository.ResetUserPassword(validUser, string.Empty, string.Empty);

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
            await using var context = GetFakeUserContext("CreateNewUser");
            var userRepository = GetFakeUserRepository(context);
            var validUser = new ApplicationUser
            {
                UserName = "user4@user4.net",
                Email = "user4@user4.net",
                PhoneNumber = "0000000000",
                GivenName = "unit",
                FamilyName = "test"
            };

            var alreadyExistingUser = Users.First();

            //Act
            var validResult = await userRepository.CreateNewUser(validUser);

            var alreadyExisting = await userRepository.CreateNewUser(alreadyExistingUser);

            var nullUserResult = await userRepository.CreateNewUser(null);

            // Assert
            validResult.IsOk.ShouldBe(true);

            alreadyExisting.IsOk.ShouldBe(false);
            alreadyExisting.IsError.ShouldBe(true);

            nullUserResult.IsOk.ShouldBe(false);
            nullUserResult.IsError.ShouldBe(true);
        }

        [Test]
        public async Task GetEmailVerificationToken_userToProduceTokenFor_ReturnEmailToken()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetEmailVerificationToken");
            var userRepository = GetFakeUserRepository(context);
            var validUser = Users.First();

            //Act
            var validResult = await userRepository.GetEmailVerificationToken(validUser);
            var nullUserResult = await userRepository.GetEmailVerificationToken(null);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Entity.ShouldNotBeNull();

            nullUserResult.IsOk.ShouldBe(false);
            nullUserResult.IsError.ShouldBe(true);
        }

        [Test]
        public async Task ConfirmUserEmail_userIdAndToken_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("ConfirmUserEmail");
            var userRepository = GetFakeUserRepository(context);
            var validUser = Users.First();

            //Act
            var validResult = await userRepository.ConfirmUserEmail(validUser, string.Empty); // this token is generated and limited in time
            var nullUserResult = await userRepository.ConfirmUserEmail(null, string.Empty);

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
            var userRepository = GetFakeUserRepository(context);
            var validUser = Users.First();
            var newEmail = "okEmail@email.mail";

            //Act
            var validResult = await userRepository.ChangeUserEmail(validUser, newEmail, null);
            var nullUserResult = await userRepository.ChangeUserEmail(null, newEmail, null);
            var nullNewEmailResult = await userRepository.ChangeUserEmail(validUser, string.Empty, null);

            // Assert
            validResult.IsOk.ShouldBe(true);

            nullUserResult.IsOk.ShouldBe(false);
            nullUserResult.IsError.ShouldBe(true);

            nullNewEmailResult.IsOk.ShouldBe(false);
            nullNewEmailResult.IsError.ShouldBe(true);
        }

        [Test]
        public async Task ChangeUserInfos_newUserInfos_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("UpdateUserAsync");
            var userRepository = GetFakeUserRepository(context);
            var validUser = Users.First();
            validUser.GivenName = "updated";

            //Act
            var validResult = await userRepository.UpdateUserAsync(validUser);
            var nullUserResult = await userRepository.UpdateUserAsync(null);

            var updatedUser = await userRepository.GetUserById(validUser.Id);

            // Assert
            validResult.IsOk.ShouldBe(true);
            updatedUser.Entity.GivenName.ShouldBe("updated");

            nullUserResult.IsOk.ShouldBe(false);
            nullUserResult.IsError.ShouldBe(true);
        }

        [Test]
        public async Task SoftDeleteUser_userId_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("SoftDeleteUser");
            var userRepository = GetFakeUserRepository(context);
            var validUser = Users.First();
            
            //Act
            var validResult = await userRepository.SoftDeleteUser(validUser);

            var userAfterDelete = await userRepository.GetUserById(validUser.Id);

            // Assert
            validResult.IsOk.ShouldBe(true);

            userAfterDelete.IsOk.ShouldBe(true);
            userAfterDelete.Entity.UserName.Contains("Deleted").ShouldBe(true);
        }

        [Test]
        public async Task DisableUser_userId_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("DisableUserAsync");
            var userRepository = GetFakeUserRepository(context);
            var validUser = Users.First();

            //Act
            var validResult = await userRepository.DisableUserAsync(validUser);

            var userAfterUpdate = await userRepository.GetUserById(validUser.Id);

            // Assert
            validResult.IsOk.ShouldBe(true);

            userAfterUpdate.IsOk.ShouldBe(true);
            userAfterUpdate.Entity.LockoutEnd.ShouldBe(DateTimeOffset.MaxValue);
        }

        [Test]
        public async Task EnableUser_userId_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("EnableUserAsync");
            var userRepository = GetFakeUserRepository(context);
            var validUser = Users.First();

            //Act
            var validResult = await userRepository.EnableUserAsync(validUser);

            var userAfterUpdate = await userRepository.GetUserById(validUser.Id);

            // Assert
            validResult.IsOk.ShouldBe(true);

            userAfterUpdate.IsOk.ShouldBe(true);
            userAfterUpdate.Entity.LockoutEnd.ShouldBe(DateTimeOffset.MinValue);
        }

        [Test]
        public async Task GetUserRoles_user_ReturnUserRolesList()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetUserRoles");
            var userRepository = GetFakeUserRepository(context);
            var validUser = Users.First();

            //Act
            var validResult = await userRepository.GetUserRoles(validUser);

            // Assert
            validResult.IsOk.ShouldBe(true);
            validResult.Entity.Count.ShouldBe(UserRoles.Count(x => x.UserId == validUser.Id));
        }

        [Test]
        public async Task AddToRoles_userIdAndListOfRoles_ReturnUserRolesList()
        {
            //Arrange
            await using var context = GetFakeUserContext("AddUserToRoles");
            var userRepository = GetFakeUserRepository(context);
            var validUser = Users.Last();
            var roleList = Roles.Where(r =>
                    UserRoles.All(ur => ur.UserId != validUser.Id))
                .Select(r => r.Name)
                .ToList();

            //Act
            var validResult = await userRepository.AddUserToRoles(validUser, roleList);
            var nullUserIdResult = await userRepository.AddUserToRoles(null, roleList);
            var notExistingRoleResult = await userRepository.AddUserToRoles(validUser, new List<string>
            {
                "nonexistent"
            });

            // Assert
            validResult.IsOk.ShouldBe(true);

            nullUserIdResult.IsOk.ShouldBe(false);
            nullUserIdResult.IsError.ShouldBe(true);

            notExistingRoleResult.IsOk.ShouldBe(false);
            notExistingRoleResult.IsError.ShouldBe(true);
        }

        [Test]
        public async Task RemoveFromRoles_userIdAndListOfRoles_ReturnUserRolesList()
        {
            //Arrange
            await using var context = GetFakeUserContext("RemoveUserFromRoles");
            var userRepository = GetFakeUserRepository(context);
            var validUser = Users.First();
            var roleList = new List<string>
            {
                Roles.First().Name
            };

            //Act
            var validResult = await userRepository.RemoveUserFromRoles(validUser, roleList);
            var nullUserIdResult = await userRepository.RemoveUserFromRoles(null, roleList);


            // Assert
            validResult.IsOk.ShouldBe(true);

            nullUserIdResult.IsOk.ShouldBe(false);
            nullUserIdResult.IsError.ShouldBe(true);
        }

        private UserRepository GetFakeUserRepository(ApplicationDbContext context)
        {
            var userManagerFake = TestUserManager(new UserStore<ApplicationUser>(context));

            return new UserRepository(userManagerFake, context);
        }
    }
}
