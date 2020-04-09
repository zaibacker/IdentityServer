using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FakeItEasy;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using Shouldly;
using TMSIdentityServer.DataAccess;
using TMSIdentityServer.DataAccess.Repositories;
using TMSIdentityServer.Shared.Models.WebApi.RequestObject;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;
using TMSIdentityServer.Web.Api.Admin;

namespace TMSIdentityServer.Web.Test.Api.Admin
{
    public class RolesControllerTest : BaseControllerTest
    {
        [Test]
        public async Task GetRoleList_NoInput_ReturnRoleList()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetRolesList");
            var rolesController = GetFakeRoleService(context);

            //Act
            var result = await rolesController.GetRoleList(CancellationToken.None);

            // Assert
            result.ShouldNotBeNull();
            (result as OkObjectResult).ShouldNotBeNull();
            (result as OkObjectResult).StatusCode.ShouldBe(StatusCodes.Status200OK);
            (result as OkObjectResult).Value.ShouldBeOfType(typeof(List<RoleResponse>));
            ((result as OkObjectResult).Value as List<RoleResponse>)?.Count.ShouldBe(Roles.Count);
            ((result as OkObjectResult).Value as List<RoleResponse>)?.All(a =>
                Roles.Any(p => p.Name == a.RoleName)).ShouldBe(true);
        }

        [Test]
        public async Task GetRoleByName_roleName_ReturnRole()
        {
            //Arrange
            await using var context = GetFakeUserContext("GetRoleByName");
            var rolesController = GetFakeRoleService(context);
            var validName = Roles.First().Name;
            var notValidName = "nonexistent";

            //Act
            var validResult = await rolesController.GetRoleByName(validName);
            var notValidResult = await rolesController.GetRoleByName(notValidName);

            // Assert
            validResult.ShouldNotBeNull();
            (validResult as OkObjectResult).ShouldNotBeNull();
            (validResult as OkObjectResult).StatusCode.ShouldBe(StatusCodes.Status200OK);
            (validResult as OkObjectResult).Value.ShouldBeOfType(typeof(RoleResponse));
            ((validResult as OkObjectResult).Value as RoleResponse)?.RoleName.ShouldBe(validName);

            notValidResult.ShouldNotBeNull();
            (notValidResult as NotFoundObjectResult).ShouldNotBeNull();
            (notValidResult as NotFoundObjectResult).StatusCode.ShouldBe(StatusCodes.Status404NotFound);
        }

        [Test]
        public async Task CreateNewRole_newRoleRequest_ReturnCreatedRole()
        {
            //Arrange
            await using var context = GetFakeUserContext("CreateNewRole");
            var rolesController = GetFakeRoleService(context);
            var validRequest = new CreateRoleRequest
            {
                RoleToCreate = "nonexistent"
            };

            var notValidRequest = new CreateRoleRequest
            {
                RoleToCreate = Roles.Last().Name
            };

            //Act
            var validResult = await rolesController.CreateNewRole(validRequest);
            var notValidResult = await rolesController.CreateNewRole(notValidRequest);

            // Assert
            validResult.ShouldNotBeNull();
            (validResult as CreatedAtRouteResult).ShouldNotBeNull();
            (validResult as CreatedAtRouteResult).StatusCode.ShouldBe(StatusCodes.Status201Created);
            (validResult as CreatedAtRouteResult).Value.ShouldBeOfType(typeof(RoleResponse));
            ((validResult as CreatedAtRouteResult).Value as RoleResponse)?.RoleName.ShouldBe(validRequest.RoleToCreate);

            notValidResult.ShouldNotBeNull();
            (notValidResult as ConflictObjectResult).ShouldNotBeNull();
            (notValidResult as ConflictObjectResult).StatusCode.ShouldBe(StatusCodes.Status409Conflict);
        }

        [Test]
        public async Task DeleteRole_deleteRoleRequest_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeUserContext("DeleteRole");
            var rolesController = GetFakeRoleService(context);
            var validRequest = new DeleteRoleRequest
            {
                RoleToDelete = Roles.Last().Name
            };

            var notValidRequest = new DeleteRoleRequest
            {
                RoleToDelete = Roles.First().Name
            };

            var noneValidRequest = new DeleteRoleRequest
            {
                RoleToDelete = "nonexistent"
            };

            //Act
            var validResult = await rolesController.DeleteRole(validRequest, CancellationToken.None);
            var notValidResult = await rolesController.DeleteRole(notValidRequest, CancellationToken.None);
            var noneExistingResult = await rolesController.DeleteRole(noneValidRequest, CancellationToken.None);

            // Assert
            validResult.ShouldNotBeNull();
            (validResult as NoContentResult).ShouldNotBeNull();
            (validResult as NoContentResult).StatusCode.ShouldBe(StatusCodes.Status204NoContent);

            notValidResult.ShouldNotBeNull();
            (notValidResult as ConflictObjectResult).ShouldNotBeNull();
            (notValidResult as ConflictObjectResult).StatusCode.ShouldBe(StatusCodes.Status409Conflict);

            noneExistingResult.ShouldNotBeNull();
            (noneExistingResult as NotFoundObjectResult).ShouldNotBeNull();
            (noneExistingResult as NotFoundObjectResult).StatusCode.ShouldBe(StatusCodes.Status404NotFound);
        }

        private RolesController GetFakeRoleService(ApplicationDbContext context)
        {
            var roleServiceFakeLogger = A.Fake<ILogger<Services.RoleService.RoleService>>();
            var rolesControllerFakeLogger = A.Fake<ILogger<RolesController>>();

            var roleManagerFake = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context),
                new[] { new RoleValidator<IdentityRole>() },
                new UpperInvariantLookupNormalizer(),
                new IdentityErrorDescriber(),
                A.Fake<ILogger<RoleManager<IdentityRole>>>());

            var roleServiceFake = new Services.RoleService.RoleService(new RoleRepository(roleManagerFake, context),
                null,
                roleServiceFakeLogger);

            return new RolesController(rolesControllerFakeLogger, roleServiceFake);
        }

    }
}
