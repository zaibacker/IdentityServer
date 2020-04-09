using NUnit.Framework;
using Shouldly;
using TMSIdentityServer.Shared.Helpers.CustomValidation;

namespace TMSIdentityServer.Services.Test.Helpers.CustomValidation
{
    public class IsValidPhoneNumberTests
    {
        [Test]
        public void IsValidPhoneNumber_ValidPhoneNumber_ReturnTrue()
        {
            //Arrange
            var phoneNumber = "08065412365";

            //Act
            var response = PhoneNumberValidator.IsValidPhoneNumber(phoneNumber);

            // Assert
            response.ShouldBeTrue();
        }

        [Test]
        public void IsValidPhoneNumber_NotValidPhoneNumber_ReturnFalse()
        {
            //Arrange
            var phoneNumberOne = "";
            var phoneNumberTwo = "08AS065412365";
            var phoneNumberThree = "080654123650000000000000000000000000000000000000000000000000000000";

            //Act
            var responseOne = PhoneNumberValidator.IsValidPhoneNumber(phoneNumberOne);
            var responseTwo = PhoneNumberValidator.IsValidPhoneNumber(phoneNumberTwo);
            var responseThree = PhoneNumberValidator.IsValidPhoneNumber(phoneNumberThree);

            // Assert
            responseOne.ShouldBeFalse();
            responseTwo.ShouldBeFalse();
            responseThree.ShouldBeFalse();
        }
    }
}
