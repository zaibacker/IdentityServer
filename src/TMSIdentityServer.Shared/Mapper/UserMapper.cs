using TMSIdentityServer.Shared.Models.Entities;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Shared.Mapper
{
    public static class UserMapper
    {
        public static UserInfos Map(ApplicationUser user)
        {
            return new UserInfos
            {
                UserId = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                ConfirmedEmail = user.EmailConfirmed,
                FirstName = user.FirstName,
                LastName = user.LastName,
                StoreId = user.StoreId
            };
        }

        public static UserNameAndIdResponse MapLookUp(ApplicationUser user)
        {
            return new UserNameAndIdResponse
            {
                UserId = user.Id,
                UserName = user.UserName,
                UserUrlProfile = user.Url
            };
        }

        public static UserUrlProfileResponse MapUrlProfile(ApplicationUser user)
        {
            return new UserUrlProfileResponse
            {
                Email = user.Email,
                UserUrlProfile = user.Url
            };
        }

    }
}
