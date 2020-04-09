using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FakeItEasy;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using Shouldly;
using TMSIdentityServer.DataAccess.Repositories;

namespace TMSIdentityServer.DataAccess.Test.RepositoriesTest
{
    public class RoleRepositoryTest : BaseRepositoriesTest
    {
        [Test]
        public async Task GetRolesList_NoInput_ReturnListOfRoles()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetRolesList");
            var roleRepository = GetFakeRoleRepository(context);

            //Act
            var result = await roleRepository.GetRolesList(CancellationToken.None);

            // Assert
            result.IsOk.ShouldBe(true);
            result.Entity.Count().ShouldBe(Roles.Count);
        }

        [Test]
        public async Task GetApisName_NoInput_ReturnDesiredRole()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetRoleByName");
            var roleRepository = GetFakeRoleRepository(context);
            var roleName = Roles.First().Name;

            //Act
            var result = await roleRepository.GetRoleByName(roleName);

            // Assert
            result.IsOk.ShouldBe(true);
            result.Entity.Name.ShouldBe(roleName);
        }

        [Test]
        public async Task CreateNewRole_GiveName_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("CreateRole");
            var roleRepository = GetFakeRoleRepository(context);

            var newRole = new IdentityRole("newRole")
            {
                NormalizedName = "newRole".ToUpper()
            };

            //Act
            var createRoleResult = await roleRepository.CreateRole(newRole);
            var noneValidCreateRoleResult = await roleRepository.CreateRole(null);

            // Assert
            createRoleResult.IsOk.ShouldBe(true);
            createRoleResult.IsNotFound.ShouldBe(false);
            createRoleResult.IsError.ShouldBe(false);

            noneValidCreateRoleResult.IsOk.ShouldBe(false);
            noneValidCreateRoleResult.IsError.ShouldBe(true);
        }

        [Test]
        public async Task DeleteRoleByName_GiveScope_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("DeleteRole");
            var roleRepository = GetFakeRoleRepository(context);
            var notUsedRole = Roles.Last();

            //Act
            var deleteRoleResult = await roleRepository.DeleteRole(notUsedRole);

            // Assert
            deleteRoleResult.IsOk.ShouldBe(true);
            deleteRoleResult.IsNotFound.ShouldBe(false);
            deleteRoleResult.IsError.ShouldBe(false);
        }

        private RoleRepository GetFakeRoleRepository(ApplicationDbContext context)
        {
            var roleManagerFake = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context),
                new[] { new RoleValidator<IdentityRole>() },
                new UpperInvariantLookupNormalizer(),
                new IdentityErrorDescriber(),
                A.Fake<ILogger<RoleManager<IdentityRole>>>());

            return new RoleRepository(roleManagerFake, context);
        }
    }
}
