using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Identity;
using NUnit.Framework;
using Shouldly;
using TMSIdentityServer.DataAccess.DbQueries;

namespace TMSIdentityServer.DataAccess.Test.DbQueries
{
    public class RoleQueriesTests
    {
        private IQueryable<IdentityRole> _roles;
        private IQueryable<IdentityUserRole<string>> _userRoles;

        [SetUp]
        public void SetUp()
        {
            _roles = new List<IdentityRole>
            {
                new IdentityRole { Name = "test"},
                new IdentityRole { Name = "test2"},
                new IdentityRole { Name = "test3"},
                new IdentityRole { Name = "test4"}
            }.AsQueryable();

            _userRoles = new List<IdentityUserRole<string>>
            {
                new IdentityUserRole<string>
                {
                    RoleId = "123",
                    UserId = "963"
                },
                new IdentityUserRole<string>
                {
                    RoleId = "456",
                    UserId = "852"
                },
                new IdentityUserRole<string>
                {
                    RoleId = "789",
                    UserId = "741"
                },
                new IdentityUserRole<string>
                {
                    RoleId = "789",
                    UserId = "562"
                },
                new IdentityUserRole<string>
                {
                    RoleId = "789",
                    UserId = "984"
                },
                new IdentityUserRole<string>
                {
                    RoleId = "789",
                    UserId = "362"
                },
                new IdentityUserRole<string>
                {
                    RoleId = "147",
                    UserId = "357"
                }
            }.AsQueryable();
        }

        [Test]
        public void RoleQueries_validName_ReturnApiWithThatName()
        {
            //Arrange
            var roleName = "test2";

            //Act
            var response1 = _roles.GetRoleByName(roleName).SingleOrDefault();

            // Assert
            response1.ShouldNotBeNull();
            response1.ShouldBe(_roles.Single(x => x.Name == roleName));
        }

        [Test]
        public void RoleQueries_roleId_ReturnListOfUserIdInThisRole()
        {
            //Arrange
            var roleId = "789";

            //Act
            var response1 = _userRoles.GetUserInRoleIdList(roleId).ToList();

            // Assert
            response1.ShouldNotBeNull();
            response1.Any().ShouldBe(true);
            response1.Count.ShouldBe(_userRoles.Count(ur => ur.RoleId == roleId));
        }
    }
}