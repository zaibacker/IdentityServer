using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using EnsureThat;
using IdentityModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TMSIdentityServer.DataAccess.Repositories.Interfaces;
using TMSIdentityServer.DataAccess.ResultModel;
using TMSIdentityServer.Shared;
using TMSIdentityServer.Shared.Models.Entities;
using TMSIdentityServer.Shared.Models.StoredProcessResult;

namespace TMSIdentityServer.DataAccess.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserRepository(UserManager<ApplicationUser> userManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<RepertoryResult<IEnumerable<ApplicationUser>>> GetUserList()
        {
            try
            {
                return RepertoryResult<IEnumerable<ApplicationUser>>.Ok(await _userManager.Users.ToListAsync());
            }
            catch (Exception e)
            {
                return RepertoryResult<IEnumerable<ApplicationUser>>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<ApplicationUser>> GetUserById(string userId)
        {
            try
            {
                var result = await _userManager.FindByIdAsync(userId);

                if (result == null)
                    return RepertoryResult<ApplicationUser>.NotFound($"GetUserById, Couldn't find the user : [{userId}]");

                return RepertoryResult<ApplicationUser>.Ok(result);
            }
            catch (Exception e)
            {
                return RepertoryResult<ApplicationUser>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<ApplicationUser>> GetUserByName(string userName)
        {
            try
            {
                var result = await _userManager.FindByNameAsync(userName);

                if (result == null)
                    return RepertoryResult<ApplicationUser>.NotFound($"GetUserByName, Couldn't find the user : [{userName}]");

                return RepertoryResult<ApplicationUser>.Ok(result);
            }
            catch (Exception e)
            {
                return RepertoryResult<ApplicationUser>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<ApplicationUser>> GetUserByEmail(string email)
        {
            try
            {
                var result = await _userManager.FindByEmailAsync(email);

                if (result == null)
                    return RepertoryResult<ApplicationUser>.NotFound($"GetUserByEmail, Couldn't find the user : [{email}]");

                return RepertoryResult<ApplicationUser>.Ok(result);
            }
            catch (Exception e)
            {
                return RepertoryResult<ApplicationUser>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<IEnumerable<Claim>>> GetUserClaims(ApplicationUser user)
        {
            try
            {
                var result = await _userManager.GetClaimsAsync(user);

                return RepertoryResult<IEnumerable<Claim>>.Ok(result.ToList());
            }
            catch (Exception e)
            {
                return RepertoryResult<IEnumerable<Claim>>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<Claim>> GetUserAddressClaim(ApplicationUser user)
        {
            try
            {
                var allClaims = await _userManager.GetClaimsAsync(user);

                var addressClaim = allClaims.SingleOrDefault(c => c.Type == JwtClaimTypes.Address);

                return RepertoryResult<Claim>.Ok(addressClaim);
            }
            catch (Exception e)
            {
                return RepertoryResult<Claim>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResultNoData> RemoveUserClaim(ApplicationUser user, Claim claim)
        {
            try
            {
                var result = await _userManager.RemoveClaimAsync(user, claim);

                if (result.Succeeded == false)
                    return RepertoryResultNoData.Error(result.Errors.FirstOrDefault()?.Description);

                return RepertoryResultNoData.Ok();
            }
            catch (Exception e)
            {
                return RepertoryResultNoData.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResultNoData> RemoveUserClaims(ApplicationUser user, IEnumerable<Claim> claim)
        {
            try
            {
                var result = await _userManager.RemoveClaimsAsync(user, claim);

                if (result.Succeeded == false)
                    return RepertoryResultNoData.Error(result.Errors.FirstOrDefault()?.Description);

                return RepertoryResultNoData.Ok();
            }
            catch (Exception e)
            {
                return RepertoryResultNoData.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResultNoData> AddOrUpdateClaimToUser(ApplicationUser user, Claim claimToCreateOrUpdate)
        {
            try
            {
                var userClaims = await _userManager.GetClaimsAsync(user);

                var doClaimAlreadyExist = userClaims
                    .SingleOrDefault(c => c.Type == claimToCreateOrUpdate.Type);

                if (doClaimAlreadyExist == null)
                {
                    var result = await _userManager
                        .AddClaimAsync(user, claimToCreateOrUpdate);

                    if (result.Succeeded == false)
                        return RepertoryResultNoData.Error(result.Errors.FirstOrDefault()?.Description);
                }
                else
                {
                    var result = await _userManager
                        .ReplaceClaimAsync(user, doClaimAlreadyExist, claimToCreateOrUpdate);

                    if (result.Succeeded == false)
                        return RepertoryResultNoData.Error(result.Errors.FirstOrDefault()?.Description);
                }

                return RepertoryResultNoData.Ok();
            }
            catch (Exception e)
            {
                return RepertoryResultNoData.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResultNoData> ResetUserPassword(ApplicationUser user, string resetCode, string password)
        {
            try
            {
                var result = await _userManager
                    .ResetPasswordAsync(user, resetCode, password);

                if (result.Succeeded == false)
                    return RepertoryResultNoData.Error(result.Errors.FirstOrDefault()?.Description);

                return RepertoryResultNoData.Ok();
            }
            catch (Exception e)
            {
                return RepertoryResultNoData.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<string>> GetResetPasswordCode(ApplicationUser user)
        {
            try
            {
                var code = await _userManager.GeneratePasswordResetTokenAsync(user);

                if (string.IsNullOrEmpty(code))
                    return RepertoryResult<string>.Error("Could generate a reset password");

                return RepertoryResult<string>.Ok(code);
            }
            catch (Exception e)
            {
                return RepertoryResult<string>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResultNoData> ChangeUserEmail(ApplicationUser user, string newEmail, string emailChangeToken)
        {
            try
            {
                EnsureArg.IsNotNullOrEmpty(newEmail, nameof(newEmail));

                var result = await _userManager
                    .ChangeEmailAsync(user, newEmail, emailChangeToken);

                var updateUser = await _userManager.FindByEmailAsync(newEmail);

                updateUser.EmailConfirmed = false;

                var emailNotConfirmedResult = await _userManager.UpdateAsync(updateUser);

                if (result.Succeeded == false || emailNotConfirmedResult.Succeeded == false)
                    return RepertoryResultNoData.Error(result.Errors.FirstOrDefault()?.Description + emailNotConfirmedResult.Errors.FirstOrDefault()?.Description);

                return RepertoryResultNoData.Ok();
            }
            catch (Exception e)
            {
                return RepertoryResultNoData.Error(e, e.Message);
            }
        }
        
        public async Task<RepertoryResultNoData> UpdateUserAsync(ApplicationUser user)
        {
            try
            {
                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded == false)
                    return RepertoryResultNoData.Error($"Error when trying to update the user for id: {user.Id} error : {result.Errors.FirstOrDefault()?.Description}");

                return RepertoryResultNoData.Ok();
            }
            catch (Exception e)
            {
                return RepertoryResultNoData.Error(e, e.Message);
            }
        }
        
        public async Task<RepertoryResult<string>> GetChangeUserEmailToken(ApplicationUser user, string newEmail)
        {
            try
            {
                var code = await _userManager.GenerateChangeEmailTokenAsync(user, newEmail);

                if (string.IsNullOrEmpty(code))
                    return RepertoryResult<string>.Error("Could not generate a new Email Token");

                return RepertoryResult<string>.Ok(code);
            }
            catch (Exception e)
            {
                return RepertoryResult<string>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResultNoData> CreateNewUser(ApplicationUser user, string password)
        {
            try
            {
                var result = await _userManager.CreateAsync(user, password);

                if (result.Succeeded)
                    return RepertoryResultNoData.Ok();

                return RepertoryResultNoData.Conflict(result.Errors.FirstOrDefault()?.Description);
            }
            catch (Exception e)
            {
                return RepertoryResultNoData.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResultNoData> CreateNewUser(ApplicationUser user)
        {
            try
            {
                var result = await _userManager.CreateAsync(user);

                if (result.Succeeded)
                    return RepertoryResultNoData.Ok();

                return RepertoryResultNoData.Error(result.Errors.FirstOrDefault()?.Description);
            }
            catch (Exception e)
            {
                return RepertoryResultNoData.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<IEnumerable<SearchUserResult>>> SearchUserByValue(
            IEnumerable<string> searchValue, CancellationToken ct)
        {
            try
            {
                //todo probably wanna move to this or this project
                //_userManager.GetUsersInRoleAsync(ConstantValues.CustomerAccount);
                var sqlQuery = "EXEC [dbo].[GetAllUsers]";
                
                var queryResult = await _context.Set<SearchUserResult>()
                    .FromSqlRaw(sqlQuery)
                    .AsNoTracking()
                    .ToListAsync(ct);

                queryResult = queryResult
                    .Where(x => searchValue.Any(x.DoContains)).ToList();
                
                return RepertoryResult<IEnumerable<SearchUserResult>>.Ok(queryResult);
            }
            catch (Exception e)
            {
                return RepertoryResult<IEnumerable<SearchUserResult>>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<IEnumerable<SearchUserResult>>> GetAllUsers(CancellationToken ct)
        {
            try
            {
                //todo probably wanna move to this or this project
                //_userManager.GetUsersInRoleAsync(ConstantValues.CustomerAccount);
                var sqlQuery = "EXEC [dbo].[GetAllUsers]";

                var queryResult = await _context.Set<SearchUserResult>()
                    .FromSqlRaw(sqlQuery)
                    .AsNoTracking()
                    .ToListAsync(ct);

                queryResult = queryResult.Where(x => x.UserRoles.Contains(SystemRoles.SuperAdminAccount) == false).ToList();

                return RepertoryResult<IEnumerable<SearchUserResult>>.Ok(queryResult);
            }
            catch (Exception e)
            {
                return RepertoryResult<IEnumerable<SearchUserResult>>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<IEnumerable<ApplicationUser>>> GetAllStoreManagers()
        {
            try
            {
                //todo probably wanna move to this or this project
                var getStoreManagerResult = await _userManager.GetUsersInRoleAsync(SystemRoles.StoreManager);

                return RepertoryResult<IEnumerable<ApplicationUser>>.Ok(getStoreManagerResult);
            }
            catch (Exception e)
            {
                return RepertoryResult<IEnumerable<ApplicationUser>>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<IEnumerable<ApplicationUser>>> GetAllEumoAdmin()
        {
            try
            {
                var getStoreManagerResult = await _userManager.GetUsersInRoleAsync(SystemRoles.AdminAccount);

                return RepertoryResult<IEnumerable<ApplicationUser>>.Ok(getStoreManagerResult);
            }
            catch (Exception e)
            {
                return RepertoryResult<IEnumerable<ApplicationUser>>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<IEnumerable<ApplicationUser>>> GetAllAppUser()
        {
            try
            {
                var getStoreManagerResult = await _userManager.GetUsersInRoleAsync(SystemRoles.CustomerAccount);

                return RepertoryResult<IEnumerable<ApplicationUser>>.Ok(getStoreManagerResult);
            }
            catch (Exception e)
            {
                return RepertoryResult<IEnumerable<ApplicationUser>>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<string>> GetUserEmail(ApplicationUser user)
        {
            try
            {
                var result = await _userManager.GetEmailAsync(user);

                if (result == null)
                    return RepertoryResult<string>.NotFound($"GetUserEmail, Couldn't find the user : [{user.Id}]");

                return RepertoryResult<string>.Ok(result);
            }
            catch (Exception e)
            {
                return RepertoryResult<string>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<string>> GetUserName(ApplicationUser user)
        {
            try
            {
                var result = await _userManager.GetUserNameAsync(user);

                if (result == null)
                    return RepertoryResult<string>.NotFound($"GetUserName, Couldn't find the user : [{user.Id}]");

                return RepertoryResult<string>.Ok(result);
            }
            catch (Exception e)
            {
                return RepertoryResult<string>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<string>> GetEmailVerificationToken(ApplicationUser user)
        {
            try
            {
                var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);

                if (string.IsNullOrEmpty(code))
                    return RepertoryResult<string>.Error("Could not generate an email verification token");

                return RepertoryResult<string>.Ok(code);
            }
            catch (Exception e)
            {
                return RepertoryResult<string>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResultNoData> ConfirmUserEmail(ApplicationUser user, string emailToken)
        {
            try
            {
                var result = await _userManager.ConfirmEmailAsync(user, emailToken);

                if (result.Succeeded == false)
                    return RepertoryResultNoData.Error(result.Errors.FirstOrDefault()?.Description);

                return RepertoryResultNoData.Ok();
            }
            catch (Exception e)
            {
                return RepertoryResultNoData.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResultNoData> IsUserEmailConfirmed(ApplicationUser user)
        {
            try
            {
                var result = await _userManager.IsEmailConfirmedAsync(user);

                if (result)
                    return RepertoryResultNoData.Ok();

                return RepertoryResultNoData.NotFound($"IsUserEmailConfirmed, user email is not confirmed for email : [{user.Email}]");
            }
            catch (Exception e)
            {
                return RepertoryResultNoData.Error(e.Message);
            }
        }

        public async Task<RepertoryResultNoData> DeleteUser(ApplicationUser user)
        {
            try
            {
                var claims = await _userManager.GetClaimsAsync(user);

                var claimsDeleted = await _userManager.RemoveClaimsAsync(user, claims);

                if (claimsDeleted.Succeeded == false)
                    return RepertoryResultNoData.Error(claimsDeleted.Errors.FirstOrDefault()?.Description);

                var result = await _userManager.DeleteAsync(user);

                if (result.Succeeded == false)
                    return RepertoryResultNoData.Error(result.Errors.FirstOrDefault()?.Description);

                return RepertoryResultNoData.Ok();
            }
            catch (Exception e)
            {
                return RepertoryResultNoData.Error(e.Message);
            }
        }

        public async Task<RepertoryResultNoData> SoftDeleteUser(ApplicationUser user)
        {
            try
            {
                user.SetAsDeleted();

                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded == false)
                    return RepertoryResultNoData.Error(result.Errors.FirstOrDefault()?.Description);

                return RepertoryResultNoData.Ok();
            }
            catch (Exception e)
            {
                return RepertoryResultNoData.Error(e, e.Message);
            }
        }
        
        public async Task<RepertoryResult<ApplicationUser>> FindExternalLoginUser(string provider, string providerUserId)
        {
            try
            {
                var user = await _userManager.FindByLoginAsync(provider, providerUserId);

                return RepertoryResult<ApplicationUser>.Ok(user);
            }
            catch (Exception e)
            {
                return RepertoryResult<ApplicationUser>.Error(e.Message);
            }
        }

        public async Task<RepertoryResult<IdentityResult>> AddExternalLogin(ApplicationUser user, UserLoginInfo loginInfos)
        {
            try
            {
                var result = await _userManager.AddLoginAsync(user, loginInfos);

                if (result.Succeeded)
                    return RepertoryResult<IdentityResult>.Ok(result);

                return RepertoryResult<IdentityResult>.Error(result.Errors.FirstOrDefault()?.Description);
            }
            catch (Exception e)
            {
                return RepertoryResult<IdentityResult>.Error(e.Message);
            }
        }

        public async Task<RepertoryResult<IdentityResult>> AddClaimsToUser(ApplicationUser user, IEnumerable<Claim> claims)
        {
            try
            {
                var result = await _userManager.AddClaimsAsync(user, claims);
                
                if (result.Succeeded)
                    return RepertoryResult<IdentityResult>.Ok(result);

                return RepertoryResult<IdentityResult>.Error(result.Errors.FirstOrDefault()?.Description);
            }
            catch (Exception e)
            {
                return RepertoryResult<IdentityResult>.Error(e.Message);
            }
        }

        public async Task<RepertoryResult<IdentityResult>> AddUserToRole(ApplicationUser user, string roleWanted)
        {
            try
            {
                var result = await _userManager.AddToRoleAsync(user, roleWanted);

               if (result.Succeeded)
                    return RepertoryResult<IdentityResult>.Ok(result);

                return RepertoryResult<IdentityResult>.Error(result.Errors.FirstOrDefault()?.Description);
            }
            catch (Exception e)
            {
                return RepertoryResult<IdentityResult>.Error(e.Message);
            }
        }

        public async Task<RepertoryResult<IdentityResult>> AddUserToRoles(ApplicationUser user, IEnumerable<string> rolesWanted)
        {
            try
            {
                var result = await _userManager.AddToRolesAsync(user, rolesWanted);

                if (result.Succeeded)
                    return RepertoryResult<IdentityResult>.Ok(result);

                return RepertoryResult<IdentityResult>.Error(result.Errors.FirstOrDefault()?.Description);
            }
            catch (Exception e)
            {
                return RepertoryResult<IdentityResult>.Error(e.Message);
            }
        }

        public async Task<RepertoryResult<IdentityResult>> RemoveUserFromRoles(ApplicationUser user, IEnumerable<string> rolesToRemove)
        {
            try
            {
                var result = await _userManager.RemoveFromRolesAsync(user, rolesToRemove);

                if (result.Succeeded)
                    return RepertoryResult<IdentityResult>.Ok(result);

                return RepertoryResult<IdentityResult>.Error(result.Errors.FirstOrDefault()?.Description);
            }
            catch (Exception e)
            {
                return RepertoryResult<IdentityResult>.Error(e.Message);
            }
        }

        public async Task<RepertoryResult<IReadOnlyList<string>>> GetUserRoles(ApplicationUser user)
        {
            try
            {
                var result = await _userManager.GetRolesAsync(user);

                if (result.Any())
                    return RepertoryResult<IReadOnlyList<string>>.Ok(result.ToList());

                return RepertoryResult<IReadOnlyList<string>>.Error($"No roles found for user : {user.Id}");
            }
            catch (Exception e)
            {
                return RepertoryResult<IReadOnlyList<string>>.Error(e.Message);
            }
        }

        public async Task<RepertoryResultNoData> DisableUserAsync(ApplicationUser user)
        {
            try
            {
                var result = await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);

                if (result.Succeeded)
                    return RepertoryResultNoData.Ok();

                return RepertoryResultNoData.Error(result.Errors.FirstOrDefault()?.Description);
            }
            catch (Exception e)
            {
                return RepertoryResultNoData.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResultNoData> EnableUserAsync(ApplicationUser user)
        {
            try
            {
                var result = await _userManager
                    .SetLockoutEndDateAsync(user, DateTimeOffset.MinValue);

                if (result.Succeeded)
                    return RepertoryResultNoData.Ok();

                return RepertoryResultNoData.Error(result.Errors.FirstOrDefault()?.Description);
            }
            catch (Exception e)
            {
                return RepertoryResultNoData.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResultNoData> SetUserAsDisabledAsync(ApplicationUser user)
        {
            try
            {
                user.IsEnable = false;

                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                    return RepertoryResultNoData.Ok();

                return RepertoryResultNoData.Error(result.Errors.FirstOrDefault()?.Description);
            }
            catch (Exception e)
            {
                return RepertoryResultNoData.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResultNoData> SetUserAsEnabledAsync(ApplicationUser user)
        {
            try
            {
                user.IsEnable = true;

                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                    return RepertoryResultNoData.Ok();

                return RepertoryResultNoData.Error(result.Errors.FirstOrDefault()?.Description);
            }
            catch (Exception e)
            {
                return RepertoryResultNoData.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<IList<ApplicationUser>>> GetUsersForUserIdList(List<string> userIds,
            CancellationToken ct)
        {
            try
            {
                var getUserListByIds = await _context.Users
                    .Where(u => userIds.Contains(u.Id))
                    .ToListAsync(ct);

                if(getUserListByIds.Count == 0)
                    return RepertoryResult<IList<ApplicationUser>>.NotFound("GetUsersForUserIdList, no user found for ids");

                return RepertoryResult<IList<ApplicationUser>>.Ok(getUserListByIds);
            }
            catch (Exception e)
            {
                return RepertoryResult<IList<ApplicationUser>>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<IList<ApplicationUser>>> GetUsersUrlProfileForUserEmailList(List<string> emailList,
    CancellationToken ct)
        {
            try
            {
                var getUserListByEmail = await _context.Users
                    .Where(u => emailList.Contains(u.Email))
                    .ToListAsync(ct);

                if (getUserListByEmail.Count == 0)
                    return RepertoryResult<IList<ApplicationUser>>.NotFound("GetUsersUrlProfileForUserEmailList, no user found in email List");

                return RepertoryResult<IList<ApplicationUser>>.Ok(getUserListByEmail);
            }
            catch (Exception e)
            {
                return RepertoryResult<IList<ApplicationUser>>.Error(e, e.Message);
            }
        }


        public async Task<RepertoryResult<string>> GetUserUrlProfile(string userId ,CancellationToken ct)
        {
            try
            {
                var getUserById = await _context.Users
                    .Where(u => userId == u.Id)
                    .FirstOrDefaultAsync(ct);

                if (getUserById == null)
                {
                    return RepertoryResult<string>.NotFound($"GetUserUrlProfile, no user found with id {userId}");
                }
                else if (getUserById.Url == null)
                {
                    return RepertoryResult<string>.NotFound($"GetUserUrlProfile, no url found for the user {userId}");

                }

                return RepertoryResult<string>.Ok(getUserById.Url);
            }
            catch (Exception e)
            {
                return RepertoryResult<string>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResultNoData> SetPokePayUserId(string userId, string pokePayUserId, CancellationToken ct, bool isUpdate = false )
        {
            try
            {
                var getUserById = await _context.Users
                    .Where(u => userId == u.Id)
                    .FirstOrDefaultAsync(ct);

                if (getUserById == null)
                {
                    return RepertoryResultNoData.NotFound($"SetPokePayUserId, no user found with id {userId}");
                }
                else if (getUserById.PokePayUserId == null || isUpdate == true) //update user only if value is null or need to be updated
                {
                    try
                    {
                        getUserById.PokePayUserId = pokePayUserId;

                        var result = await _userManager.UpdateAsync(getUserById);

                        if (result.Succeeded)
                            return RepertoryResultNoData.Ok();
                        else
                            return RepertoryResultNoData.Error(result.Errors.FirstOrDefault()?.Description);
                    }
                    catch (Exception e)
                    {
                        return RepertoryResultNoData.Error(e, e.Message);
                    }
                }
            }
            catch (Exception e)
            {
                RepertoryResultNoData.Error(e, e.Message);
            }
            return RepertoryResultNoData.Ok();
        }
       
         public async Task<RepertoryResultNoData> ResetPokePayUserId(string userId,CancellationToken ct)
        {
            try
            {
                var getUserById = await _context.Users
                    .Where(u => userId == u.Id)
                    .FirstOrDefaultAsync(ct);

                if (getUserById == null)
                {
                    return RepertoryResultNoData.NotFound($"SetPokePayUserId, no user found with id {userId}");
                }
                else if (getUserById.PokePayUserId != null) 
                {
                    try
                    {
                        getUserById.PokePayUserId = null;

                        var result = await _userManager.UpdateAsync(getUserById);

                        if (result.Succeeded)
                            return RepertoryResultNoData.Ok();
                        else
                            return RepertoryResultNoData.Error(result.Errors.FirstOrDefault()?.Description);
                    }
                    catch (Exception e)
                    {
                        return RepertoryResultNoData.Error(e, e.Message);
                    }
                }
            }
            catch (Exception e)
            {
                RepertoryResultNoData.Error(e, e.Message);
            }
            return RepertoryResultNoData.Ok();
        }

        public async Task<RepertoryResult<string>> GetPokePayUserIdByEmail(string email, CancellationToken ct)
        {
            try
            {
                var getUserById = await _context.Users
                    .Where(u => email == u.Email)
                    .FirstOrDefaultAsync(ct);

                if (getUserById == null)
                {
                    return RepertoryResult<string>.NotFound($"GetPokePayUserIdByEmail, no user found with email {email}");
                }

                return RepertoryResult<string>.Ok(getUserById.PokePayUserId);
            }
            catch (Exception e)
            {
                return RepertoryResult<string>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<string>> GetPokePayUserIdByUserId(string userId, CancellationToken ct)
        {
            try
            {
                var getUserById = await _context.Users
                    .Where(u => userId == u.Id)
                    .FirstOrDefaultAsync(ct);

                if (getUserById == null)
                {
                    return RepertoryResult<string>.NotFound($"GetPokePayUserIdByUserId, no user found with id {userId}");
                }

                return RepertoryResult<string>.Ok(getUserById.PokePayUserId);
            }
            catch (Exception e)
            {
                return RepertoryResult<string>.Error(e, e.Message);
            }
        }

    }
}
