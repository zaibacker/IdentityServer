using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using TMSIdentityServer.DataAccess.ResultModel;
using TMSIdentityServer.Shared.Models.Entities;
using TMSIdentityServer.Shared.Models.StoredProcessResult;

namespace TMSIdentityServer.DataAccess.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<RepertoryResult<IEnumerable<ApplicationUser>>> GetUserList();

        Task<RepertoryResult<ApplicationUser>> GetUserById(string userId);

        Task<RepertoryResult<ApplicationUser>> GetUserByName(string userName);

        Task<RepertoryResult<ApplicationUser>> GetUserByEmail(string email);

        Task<RepertoryResult<IEnumerable<Claim>>> GetUserClaims(ApplicationUser user);

        Task<RepertoryResult<Claim>> GetUserAddressClaim(ApplicationUser user);

        Task<RepertoryResultNoData> RemoveUserClaim(ApplicationUser user, Claim claim);
        
        Task<RepertoryResultNoData> RemoveUserClaims(ApplicationUser user, IEnumerable<Claim> claim);

        Task<RepertoryResultNoData> AddOrUpdateClaimToUser(ApplicationUser user, Claim claimToCreateOrUpdate);

        Task<RepertoryResultNoData> ResetUserPassword(ApplicationUser user, string resetCode, string password);

        Task<RepertoryResult<IEnumerable<SearchUserResult>>> SearchUserByValue(IEnumerable<string> searchValue, CancellationToken ct);

        Task<RepertoryResult<IEnumerable<SearchUserResult>>> GetAllUsers(CancellationToken ct);

        Task<RepertoryResult<string>> GetResetPasswordCode(ApplicationUser user);

        Task<RepertoryResultNoData> CreateNewUser(ApplicationUser user, string password);

        Task<RepertoryResultNoData> CreateNewUser(ApplicationUser user);

        Task<RepertoryResult<string>> GetUserEmail(ApplicationUser user);

        Task<RepertoryResult<string>> GetUserName(ApplicationUser user);

        Task<RepertoryResult<string>> GetEmailVerificationToken(ApplicationUser user);

        Task<RepertoryResultNoData> ConfirmUserEmail(ApplicationUser user, string emailToken);

        Task<RepertoryResultNoData> IsUserEmailConfirmed(ApplicationUser user);

        Task<RepertoryResult<string>> GetChangeUserEmailToken(ApplicationUser user, string newEmail);

        Task<RepertoryResultNoData> ChangeUserEmail(ApplicationUser user, string newEmail, string emailChangeToken);
        
        Task<RepertoryResultNoData> DeleteUser(ApplicationUser user);

        Task<RepertoryResultNoData> SoftDeleteUser(ApplicationUser user);
        
        Task<RepertoryResult<ApplicationUser>> FindExternalLoginUser(string provider, string providerUserId);

        Task<RepertoryResult<IdentityResult>> AddExternalLogin(ApplicationUser user, UserLoginInfo loginInfos);
        
        Task<RepertoryResultNoData> DisableUserAsync(ApplicationUser user);
        
        Task<RepertoryResultNoData> EnableUserAsync(ApplicationUser user);
        
        Task<RepertoryResultNoData> SetUserAsDisabledAsync(ApplicationUser user);
        
        Task<RepertoryResultNoData> SetUserAsEnabledAsync(ApplicationUser user);
        
        Task<RepertoryResultNoData> UpdateUserAsync(ApplicationUser user);

        Task<RepertoryResult<IdentityResult>> AddClaimsToUser(ApplicationUser user, IEnumerable<Claim> claims);

        Task<RepertoryResult<IdentityResult>> AddUserToRole(ApplicationUser user, string roleWanted);

        Task<RepertoryResult<IReadOnlyList<string>>> GetUserRoles(ApplicationUser user);

        Task<RepertoryResult<IdentityResult>> RemoveUserFromRoles(ApplicationUser user, IEnumerable<string> rolesToRemove);

        Task<RepertoryResult<IdentityResult>> AddUserToRoles(ApplicationUser user, IEnumerable<string> rolesWanted);
        Task<RepertoryResult<IEnumerable<ApplicationUser>>> GetAllStoreManagers();
        Task<RepertoryResult<IEnumerable<ApplicationUser>>> GetAllEumoAdmin();
        Task<RepertoryResult<IEnumerable<ApplicationUser>>> GetAllAppUser();
        Task<RepertoryResult<IList<ApplicationUser>>> GetUsersForUserIdList(List<string> userIds, CancellationToken ct);
        Task<RepertoryResult<IList<ApplicationUser>>> GetUsersUrlProfileForUserEmailList(List<string> emailList, CancellationToken ct);
        Task<RepertoryResult<string>> GetUserUrlProfile(string userId, CancellationToken ct);
        Task<RepertoryResultNoData> SetPokePayUserId(string userId, string pokePayUserId, CancellationToken ct, bool isUpdate = false);
        Task<RepertoryResult<string>> GetPokePayUserIdByEmail(string email, CancellationToken ct);
        Task<RepertoryResult<string>> GetPokePayUserIdByUserId(string userId, CancellationToken ct);
        Task<RepertoryResultNoData> ResetPokePayUserId(string userId, CancellationToken ct);
    }
}