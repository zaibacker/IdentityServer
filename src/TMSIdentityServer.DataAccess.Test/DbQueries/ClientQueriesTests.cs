using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using IdentityServer4;
using IdentityServer4.EntityFramework.Mappers;
using IdentityServer4.Models;
using NUnit.Framework;
using Shouldly;
using TMSIdentityServer.DataAccess.DbQueries;
using TMSIdentityServer.Shared;
using ClientEntity = IdentityServer4.EntityFramework.Entities.Client;

namespace TMSIdentityServer.DataAccess.Test.DbQueries
{
    public class ClientQueriesTests
    {
        private IQueryable<ClientEntity> _client;

        [SetUp]
        public void SetUp()
        {
            _client = new List<ClientEntity>
            {
                new Client {
                    ClientId = "testId",
                    ClientName = "testName",
                    AllowedGrantTypes = GrantTypes.HybridAndClientCredentials,
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    AllowedScopes =
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "testScope1"
                    }
                }.ToEntity(),
                new Client {
                    ClientId = "testId2",
                    ClientName = "testName2",
                    AllowedGrantTypes = GrantTypes.HybridAndClientCredentials,
                    AccessTokenLifetime = 12222,
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    AllowedScopes =
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "testScope2"
                    }
                }.ToEntity(),
                new Client
                {
                    ClientId = "testId3",
                    ClientName = "testName3",
                    AllowedGrantTypes = GrantTypes.Code,
                    AllowedScopes =
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "CodeScope"
                    },
                    Claims = new List<Claim> { new Claim("ClientType", CustomJwtClaimTypes.AuthorizationCodeClient) },
                    RedirectUris = new List<string>
                    {
                        "RedirectUris1"
                    }
                }.ToEntity(),
                new Client
                {
                    ClientId = "testId4",
                    ClientName = "testName4",
                    AllowedGrantTypes = GrantTypes.ResourceOwnerPassword,
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    RequireConsent = false,
                    AllowedScopes =
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "PasswordScope"
                    }
                }.ToEntity()
            }.AsQueryable();
        }

        [Test]
        public void ClientQueries_validClientId_ReturnClientWithThatId()
        {
            //Arrange
            var clientId = "testId3";

            //Act
            var response1 = _client.GetClientByClientId(clientId).SingleOrDefault();

            // Assert
            response1.ShouldNotBeNull();
            response1.ShouldBe(_client.Single(x => x.ClientId == clientId));
        }

        [Test]
        public void ClientQueries_noInput_ReturnClientListWithAllowedScopes()
        {
            //Arrange

            //Act
            var response1 = _client.GetClients();

            // Assert
            response1.ShouldNotBeNull();
            response1.Count().ShouldBe(_client.Count());
            response1.First().AllowedScopes.ShouldNotBeNull();
            response1.First().AllowedScopes.ShouldNotBeEmpty();
        }

        [Test]
        public void ClientQueries_ResearchedScope_ReturnClientListWhichUseThisScope()
        {
            //Arrange
            var scopeName = "CodeScope";

            //Act
            var response1 = _client.GetListOfClientIdUsingScope(scopeName);

            // Assert
            response1.ShouldNotBeNull();
            response1.Count().ShouldBe(_client.Count(w => w.AllowedScopes.Any(s => s.Scope == scopeName)));
            response1.Single().ShouldBe("testId3");
        }

        [Test]
        public void ClientQueries_ClientId_ReturnClientWithFullDetails()
        {
            //Arrange
            var scopeName = "testId3";

            //Act
            var response1 = _client.GetClientFullDetailsByClientId(scopeName).SingleOrDefault();

            // Assert
            response1.ShouldNotBeNull();
            response1.ToModel().RedirectUris.Single().ShouldBe("RedirectUris1");
            response1.ToModel().AllowedScopes.Contains("CodeScope").ShouldBe(true);
        }
    }
}