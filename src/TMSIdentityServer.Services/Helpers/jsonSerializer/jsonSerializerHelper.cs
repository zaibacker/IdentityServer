using System;
using Newtonsoft.Json;

namespace TMSIdentityServer.Services.Helpers.jsonSerializer
{
    public static class JsonSerializerHelper<T> where T : class
    {
        public static ServiceResult<T> Deserialize(string objectToDeserialize)
        {
            try
            {
                if (string.IsNullOrEmpty(objectToDeserialize))
                    return ServiceResult<T>.Error("null Exception");

                var deserializeResult = JsonConvert.DeserializeObject<T>(objectToDeserialize);

                return ServiceResult<T>.Ok(deserializeResult);
            }
            catch (Exception e)
            {
                return ServiceResult<T>.Error(e.Message);
            }
        }

        public static ServiceResult<string> Serialize(T objectToSerialize)
        {
            try
            {
                if(objectToSerialize is null)
                    return ServiceResult<string>.Error("null Exception");

                var deserializeResult = JsonConvert.SerializeObject(objectToSerialize);

                return ServiceResult<string>.Ok(deserializeResult);
            }
            catch (Exception e)
            {
                return ServiceResult<string>.Error(e.Message);
            }
        }
    }
}
