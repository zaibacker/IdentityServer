using IdentityServer4.Models;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Shared.Mapper
{
    public static class ApiMapper
    {
        public static ApiResourceResponse Map(ApiResource apiResource)
        {
            return new ApiResourceResponse
            {
                ApiDisplayName = apiResource.DisplayName,
                ApiName = apiResource.Name
            };
        }
    }
}
