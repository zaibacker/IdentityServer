using NUnit.Framework;
using Shouldly;
using TMSIdentityServer.Shared.Helpers.CustomValidation;

namespace TMSIdentityServer.Services.Test.Helpers.CustomValidation
{
    public class MustBeTrueAttributeTests
    {
        private MustBeTrueAttribute _mustBeTrueTester;

        [SetUp]
        public void SetUp()
        {
            _mustBeTrueTester = new MustBeTrueAttribute();
        }

        [Test]
        public void MustBeTrue_GivenBoolObject_ReturnTrue()
        {
            //Act
            var response = _mustBeTrueTester.IsValid(true);

            // Assert
            response.ShouldBeTrue();
        }

        [Test]
        public void MustBeTrue_GivenNotBoolObject_ReturnFalse()
        {
            //Arrange
            var objectToTestOne = string.Empty;
            var objectToTestTwo = new object();

            //Act
            var responseOne = _mustBeTrueTester.IsValid(objectToTestOne);
            var responseTwo = _mustBeTrueTester.IsValid(objectToTestTwo);

            // Assert
            responseOne.ShouldBeFalse();
            responseTwo.ShouldBeFalse();
        }
    }
}
