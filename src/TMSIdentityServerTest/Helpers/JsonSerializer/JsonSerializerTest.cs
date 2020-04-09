using NUnit.Framework;
using Shouldly;
using TMSIdentityServer.Services.Helpers.jsonSerializer;
using TMSIdentityServer.Shared.Models.SerializeObject;

namespace TMSIdentityServer.Services.Test.Helpers.JsonSerializer
{
    public class JsonSerializerTest
    {
        [Test]
        public void Serialize_object_ReturnSerializedValue()
        {
            //Arrange
            var objectToSerialize = new MailAddressObject
            {
                City = "test"
            };
            
            //Act
            var validResult = JsonSerializerHelper<MailAddressObject>.Serialize(objectToSerialize);
            var nullResult = JsonSerializerHelper<MailAddressObject>.Serialize(null);

            // Assert
            validResult.IsOk.ShouldBeTrue();
            validResult.IsError.ShouldBeFalse();
            validResult.Data.ShouldNotBeNullOrEmpty();

            nullResult.IsOk.ShouldBeFalse();
            nullResult.IsError.ShouldBeTrue();
            nullResult.Data.ShouldBeNull();
        }

        [Test]
        public void Deserialize_string_ReturnDeserializedObject()
        {
            //Arrange
            var objectToDeserialize = "{\"region\":\"佐賀県\"}";

            //Act
            var validResult = JsonSerializerHelper<MailAddressObject>.Deserialize(objectToDeserialize);
            var nullResult = JsonSerializerHelper<MailAddressObject>.Deserialize(null);

            // Assert
            validResult.IsOk.ShouldBeTrue();
            validResult.IsError.ShouldBeFalse();
            validResult.Data.Prefecture.ShouldBe("佐賀県");
            
            nullResult.IsOk.ShouldBeFalse();
            nullResult.IsError.ShouldBeTrue();
        }
    }
}
