using FakeItEasy;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using Shouldly;
using TMSIdentityServer.Services.PasswordGenerator;
using TMSIdentityServer.Shared.Models.Configurations;

namespace TMSIdentityServer.Services.Test.PasswordGenerator
{
    public class PasswordGeneratorTest
    {
        private  IPasswordGeneratorService _passwordGeneratorService;

        [SetUp]
        public void SetUp()
        {
            var fakeLogger = A.Fake<ILogger<PasswordGeneratorService>>();

            var config = new PasswordGeneratorConfig
            {
                PasswordLength = 32,
                NumberOfNonAlphanumericCharacters = 16
            };

            _passwordGeneratorService = new PasswordGeneratorService(fakeLogger, config);
        }

        [Test]
        public void GeneratePassword_GeneratePassword_ReturnCorrectString()
        {
            //Act
            var response = _passwordGeneratorService.GeneratePassword();

            // Assert
            response.IsOk.ShouldBeTrue();
            response.Data.Length.ShouldBe(32);
        }
    }
}