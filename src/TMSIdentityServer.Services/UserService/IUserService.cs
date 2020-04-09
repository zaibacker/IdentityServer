using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using TMSIdentityServer.Services.Helpers.Pagination;
using TMSIdentityServer.Shared.Enum;
using TMSIdentityServer.Shared.Models.Entities;
using TMSIdentityServer.Shared.Models.WebApi.RequestObject;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Services.UserService
{
    public interface IUserService
    {
        Task<ServiceResult<IEnumerable<ApplicationUser>>> GetUserList();

        Task<ServiceResult<ApplicationUser>> GetUserById(string userId);

        Task<ServiceResult<ApplicationUser>> GetUserByName(string userName);

        Task<ServiceResult<ApplicationUser>> GetUserByEmail(string email);

        Task<ServiceResult<IEnumerable<Claim>>> GetUserClaims(ApplicationUser user);

        Task<ServiceResultNoData> AddClaimToUser(ApplicationUser user, string claimType, string value);

        Task<ServiceResultNoData> UpdateUserRole(string userName, IList<string> rolesToAssign);

        Task<ServiceResultNoData> ResetUserPassword(ApplicationUser user, string resetCode, string password);

        Task<ServiceResult<string>> GetResetPasswordCode(ApplicationUser user);

        Task<ServiceResultNoData> RegisterNewUser(string userName, string email, string phoneNumber,
                                                string password, string givenName, string familyName, string prefecture, string city);

        Task<ServiceResult<EmailQueryResponse>> GetUserEmailListByUserIds(GetUserEmailListRequest getUserList);

        Task<ServiceResult<UserInfos>> GetUserInfosByUserId(string userId);

        Task<ServiceResult<PagedList<UserSearchInfos>>> SearchUser(IEnumerable<string> searchValue,
            CancellationToken ct, 
            int pageNumber = 1,
            string urlToReturn = null,
            AuthorizationWeight authorizationWeight = AuthorizationWeight.Standard);

        Task<ServiceResult<PagedList<UserSearchInfos>>> GetAllUsers(int pageNumber,
            CancellationToken ct);

        Task<ServiceResult<string>> GetEmailVerificationToken(ApplicationUser user);

        Task<ServiceResultNoData> ConfirmUserEmail(string userId, string emailToken);

        Task<ServiceResultNoData> ChangeUserEmail(string userId, string newEmail);

        Task<ServiceResultNoData> ChangeUserInfos(string userId, UpdateUserInfosRequest newUserInfoRequest);

        Task<ServiceResultNoData> SendConfirmationEmail(string userName, string confirmationUrl);

        Task<ServiceResultNoData> RecordLastLoginDate(ApplicationUser user);

        Task<ServiceResultNoData> DeleteUser(string userId);

        Task<ServiceResultNoData> SoftDeleteUser(string userId);

        Task<ServiceResultNoData> RegisterSpecificUser(string email, string phoneNumber, string password, string givenName, string familyName, string selectedRole);
        
        Task<ServiceResultNoData> DisableUser(string userId);

        Task<ServiceResultNoData> EnableUser(string userId);

        Task<ServiceResult<IReadOnlyList<string>>> GetUserRoles(ApplicationUser user);

        Task<ServiceResultNoData> AddToRoles(string userId, IReadOnlyList<string> rolesToAddTo);

        Task<ServiceResultNoData> RemoveFromRoles(string userId, IReadOnlyList<string> rolesToRemoveFrom);
        
        Task<ServiceResult<UpdateUserEmailResponse>> UpdateUserEmailAndGetCode(string userId, string newDesiredEmail);
        
        Task<ServiceResult<GetUserConfirmationEmailTokenResponse>> GetUserConfirmationEmailToken(string userId);
        Task<ServiceResult<GetUserResetPasswordTokenResponse>> GetUserResetPasswordToken(string userId);
        Task<ServiceResultNoData> SendResetPasswordEmail(string userName, string confirmationUrl);
    }
}