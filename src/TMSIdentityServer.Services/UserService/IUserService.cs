using System;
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

        Task<ServiceResultNoData> RegisterNewUser(string userName, string email, string password,
            string firstName, string lastName, string postalCode, string phoneNumber);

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
        
        Task<ServiceResultNoData> SetPokePayUserId(string userId, string pokePayUserId,CancellationToken ct, bool isUpdate = false);

        Task<ServiceResultNoData> SendConfirmationEmail(string userName, string confirmationUrl);

        Task<ServiceResultNoData> RecordLastLoginDate(ApplicationUser user);

        Task<ServiceResultNoData> DeleteUser(string userId);

        Task<ServiceResultNoData> SoftDeleteUser(string userId);

        Task<ServiceResult<UserInfos>> RegisterSpecificUser(string userName, string email,
            string password, string selectedRole);
        
        Task<ServiceResultNoData> DisableUser(string userId);

        Task<ServiceResultNoData> EnableUser(string userId);

        Task<ServiceResult<IReadOnlyList<string>>> GetUserRoles(ApplicationUser user);

        Task<ServiceResultNoData> AddToRoles(string userId, IReadOnlyList<string> rolesToAddTo);

        Task<ServiceResultNoData> RemoveFromRoles(string userId, IReadOnlyList<string> rolesToRemoveFrom);
        
        Task<ServiceResult<UpdateUserEmailResponse>> UpdateUserEmailAndGetCode(string userId, string newDesiredEmail);
        
        Task<ServiceResult<GetUserConfirmationEmailTokenResponse>> GetUserConfirmationEmailToken(string userId);
        Task<ServiceResult<GetUserResetPasswordTokenResponse>> GetUserResetPasswordToken(string userId);
        Task<ServiceResultNoData> ResetPokepayId(string userId, CancellationToken ct);
        Task<ServiceResultNoData> SendResetPasswordEmail(string userName, string confirmationUrl);
        Task<ServiceResult<UserInfos>> CreateAdminUserAsync(CreateAdminUserRequest request);
        Task<ServiceResultNoData> EnableStoreManager(string userId, string storeId);
        Task<ServiceResultNoData> DisableStoreManager(string userId, string storeId);
        Task<ServiceResult<PagedList<UserSearchInfos>>> GetAllStoreManagerByStoreId(int pageNumber, string storeId);
        Task<ServiceResultNoData> ChangeStoreManagerInfos(string userId, string storeId, UpdateStoreManagerRequest newInfosRequest);
        Task<ServiceResult<PagedList<UserSearchInfos>>> GetAllStoreManager(int pageNumber);
        Task<ServiceResult<PagedList<UserSearchInfos>>> GetAllEumoAdmin(int pageNumber);
        Task<ServiceResult<PagedList<UserSearchInfos>>> GetAllAppUser(int pageNumber);
        Task<ServiceResultNoData> ChangeUserInfosForAdmin(string userId, AdminUpdateUserInfosRequest newInfosRequest);
        Task<ServiceResult<UserInfos>> CreateStoreManagerAsync(AdminCreateStoreManagerRequest request);
        Task<ServiceResult<UserInfos>> CreateStoreManagerAsync(CreateStoreManagerRequest request, string storeId);
        Task<ServiceResult<IReadOnlyList<UserNameAndIdResponse>>> GetUsersForUserIdList(List<string> userIds, CancellationToken ct);
        Task<ServiceResult<IReadOnlyList<UserUrlProfileResponse>>> GetUsersProfileForUserEmailList(List<string> emailList, CancellationToken ct);
        Task<ServiceResult<string>> GetUserUrlProfile(string userId, CancellationToken ct);
        Task<ServiceResult<string>> GetPokePayUserIdByEmail(string email, CancellationToken ct);
        Task<ServiceResult<string>> GetPokePayUserId(string userId, CancellationToken ct);

    }
}