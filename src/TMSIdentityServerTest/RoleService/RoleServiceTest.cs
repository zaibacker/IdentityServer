using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FakeItEasy;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using Shouldly;
using TMSIdentityServer.DataAccess;
using TMSIdentityServer.DataAccess.Repositories;

namespace TMSIdentityServer.Services.Test.RoleService
{
    public class RoleServiceTest :BaseServiceTest
    {
        [Test]
        public async Task GetRolesList_NoInput_ReturnListOfRoles()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetRolesList");
            var roleService = GetFakeRoleService(context);

            //Act
            var result = await roleService.GetRolesList(CancellationToken.None);

            // Assert
            result.IsOk.ShouldBe(true);
            result.Data.Count().ShouldBe(Roles.Count);
        }

        [Test]
        public async Task GetApisName_NoInput_ReturnDesiredRole()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetRoleByName");
            var roleService = GetFakeRoleService(context);
            var roleName = Roles.First().Name;

            //Act
            var result = await roleService.GetRoleByName(roleName);

            // Assert
            result.IsOk.ShouldBe(true);
            result.Data.Name.ShouldBe(roleName);
        }

        [Test]
        public async Task CreateNewRole_GiveName_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("CreateRole");
            var roleService = GetFakeRoleService(context);
            var roleName = "testRole6";
            var existingName = Roles.First().Name;

            //Act
            var tryCreateExistingApi = await roleService.CreateRole(existingName);

            var createRoleResult = await roleService.CreateRole(roleName);
            var getCreatedRoleResult = await roleService.GetRoleByName(roleName);

            // Assert
            tryCreateExistingApi.IsOk.ShouldBe(false);
            tryCreateExistingApi.IsConflict.ShouldBe(true);
            tryCreateExistingApi.ErrorMessage.Contains("role already exist").ShouldBe(true);

            createRoleResult.IsOk.ShouldBe(true);
            createRoleResult.IsNotFound.ShouldBe(false);
            createRoleResult.IsError.ShouldBe(false);

            getCreatedRoleResult.IsOk.ShouldBe(true);
            getCreatedRoleResult.Data.Name.ShouldBe(roleName);
        }

        [Test]
        public async Task DeleteRoleByName_GiveScope_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("DeleteRole");
            var roleService = GetFakeRoleService(context);
            var usedRole = Roles.First(r => UserRoles.First().RoleId == r.Id).Name;
            var notUsedRole = Roles.Last().Name;

            //Act
            var tryDeleteUsedRole = await roleService.DeleteRole(usedRole, CancellationToken.None);
            var tryDeleteNotUsedRole = await roleService.DeleteRole(notUsedRole, CancellationToken.None);
            
            // Assert
            tryDeleteUsedRole.IsOk.ShouldBe(false);
            tryDeleteUsedRole.IsNotFound.ShouldBe(false);
            tryDeleteUsedRole.IsConflict.ShouldBe(true);
            tryDeleteUsedRole.IsError.ShouldBe(false);
            tryDeleteUsedRole.ErrorMessage.Contains("this role is assigned to").ShouldBe(true);

            tryDeleteNotUsedRole.IsOk.ShouldBe(true);
            tryDeleteNotUsedRole.IsNotFound.ShouldBe(false);
            tryDeleteNotUsedRole.IsConflict.ShouldBe(false);
            tryDeleteNotUsedRole.IsError.ShouldBe(false);
        }
        private Services.RoleService.RoleService GetFakeRoleService(ApplicationDbContext context)
        {
            var roleServiceFakeLogger = A.Fake<ILogger<Services.RoleService.RoleService>>();

            var roleManagerFake = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context),
                new[] { new RoleValidator<IdentityRole>() },
                new UpperInvariantLookupNormalizer(),
                new IdentityErrorDescriber(),
                A.Fake<ILogger<RoleManager<IdentityRole>>>());

            return new Services.RoleService.RoleService(new RoleRepository(roleManagerFake, context),
                null,
                roleServiceFakeLogger);
        }
    }
}
