using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Security.Policy;
using System.Threading;
using System.Threading.Tasks;
using IdentityModel;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.DataAccess.Repositories.Interfaces;
using TMSIdentityServer.Services.EmailService;
using TMSIdentityServer.Services.Helpers.Pagination;
using TMSIdentityServer.Shared;
using TMSIdentityServer.Shared.Enum;
using TMSIdentityServer.Shared.Mapper;
using TMSIdentityServer.Shared.Models.Configurations;
using TMSIdentityServer.Shared.Models.Entities;
using TMSIdentityServer.Shared.Models.SerializeObject;
using TMSIdentityServer.Shared.Models.WebApi.RequestObject;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Services.UserService
{
    public class UserService : IUserService
    {
        private readonly string _confirmEmailTemplateId;
        private readonly string _resetPasswordTemplateId;
        private readonly IUserRepository _userRepertory;
        private readonly ILogger<UserService> _logger;
        private readonly IEmailService _emailService;

        public UserService(IUserRepository userRepertory,
            ILogger<UserService> logger,
            IEmailService emailService,
            SendGridConfig config)
        {
            _userRepertory = userRepertory;
            _logger = logger;
            _emailService = emailService;
            _confirmEmailTemplateId = config.ConfirmEmailToken;
            _resetPasswordTemplateId = config.ResetPasswordTemplateId;
        }

        public async Task<ServiceResult<IEnumerable<ApplicationUser>>> GetUserList()
        {
            var getUserListResult = await _userRepertory.GetUserList();

            if (getUserListResult.IsError)
                _logger.LogError($"GetUserList, an error happened : [{getUserListResult.ErrorMessage}]");

            return ServiceResult<IEnumerable<ApplicationUser>>.FromRepositoryActionResult(getUserListResult);
        }

        public async Task<ServiceResult<ApplicationUser>> GetUserById(string userId)
        {
            var getUserResult = await _userRepertory.GetUserById(userId);

            if (getUserResult.IsError)
                _logger.LogError($"GetUserById, an error happened : [{getUserResult.ErrorMessage}]");

            return ServiceResult<ApplicationUser>.FromRepositoryActionResult(getUserResult);
        }

        public async Task<ServiceResult<ApplicationUser>> GetUserByName(string userName)
        {
            var getUserResult = await _userRepertory.GetUserByName(userName);

            if (getUserResult.IsError)
                _logger.LogError($"GetUserByName, an error happened : [{getUserResult.ErrorMessage}]");

            return ServiceResult<ApplicationUser>.FromRepositoryActionResult(getUserResult);
        }

        public async Task<ServiceResult<ApplicationUser>> GetUserByEmail(string email)
        {
            var getUserResult = await _userRepertory.GetUserByEmail(email);

            if (getUserResult.IsError)
                _logger.LogError($"GetUserByEmail, an error happened : [{getUserResult.ErrorMessage}]");

            return ServiceResult<ApplicationUser>.FromRepositoryActionResult(getUserResult);
        }

        public async Task<ServiceResult<IEnumerable<Claim>>> GetUserClaims(ApplicationUser user)
        {
            var getUserClaimsResult = await _userRepertory.GetUserClaims(user);

            if (getUserClaimsResult.IsError)
                _logger.LogError($"GetUserClaims, an error happened : [{getUserClaimsResult.ErrorMessage}]");

            return ServiceResult<IEnumerable<Claim>>.FromRepositoryActionResult(getUserClaimsResult);
        }

        public async Task<ServiceResult<IReadOnlyList<string>>> GetUserRoles(ApplicationUser user)
        {
            var getUserRolesResult = await _userRepertory.GetUserRoles(user);

            if (getUserRolesResult.IsError)
                _logger.LogError($"GetUserRoles, an error happened : [{getUserRolesResult.ErrorMessage}]");

            return ServiceResult<IReadOnlyList<string>>.FromRepositoryActionResult(getUserRolesResult);
        }

        public async Task<ServiceResultNoData> UpdateUserRole(string userName, IList<string> rolesToAssign)
        {
            var userToUpdateRoles = await _userRepertory.GetUserByName(userName);

            if (userToUpdateRoles.IsOk == false)
            {
                _logger.LogWarning(
                    $"UpdateUserRole, an error happened in GetUserByName : [{userToUpdateRoles.ErrorMessage}], for the userName : [{userName}]");
                return ServiceResultNoData.Error("We couldn't find this user, please contact the dev team");
            }

            var getUserRolesResult = await _userRepertory.GetUserRoles(userToUpdateRoles.Entity);

            if (getUserRolesResult.IsError)
            {
                _logger.LogError(
                    $"UpdateUserRole, an error happened in GetUserRoles : [{getUserRolesResult.ErrorMessage}], for the userId : [{userToUpdateRoles.Entity.Id}]");
                return ServiceResultNoData.Error(getUserRolesResult.ErrorMessage);
            }

            var removeUserFromRolesResult =
                await _userRepertory.RemoveUserFromRoles(userToUpdateRoles.Entity, getUserRolesResult.Entity);

            if (removeUserFromRolesResult.IsError)
            {
                _logger.LogError(
                    $"UpdateUserRole, an error happened in RemoveUserFromRoles : [{removeUserFromRolesResult.ErrorMessage}], for the userId : [{userToUpdateRoles.Entity.Id}]");
                return ServiceResultNoData.Error(removeUserFromRolesResult.ErrorMessage);
            }

            var addUserToRolesResult = await _userRepertory.AddUserToRoles(userToUpdateRoles.Entity, rolesToAssign);

            if (addUserToRolesResult.IsError)
            {
                _logger.LogError(
                    $"UpdateUserRole, an error happened in AddUserToRoles : [{addUserToRolesResult.ErrorMessage}], for the userId : [{userToUpdateRoles.Entity.Id}]");
                return ServiceResultNoData.Error("method UpdateRole : update fail");
            }

            return ServiceResultNoData.Ok();
        }

        public async Task<ServiceResultNoData> AddClaimToUser(ApplicationUser user, string claimType, string value)
        {
            var newClaim = new Claim(claimType, value);

            var addClaimResult = await _userRepertory.AddOrUpdateClaimToUser(user, newClaim);

            if (addClaimResult.IsError)
                return ServiceResultNoData.Error(
                    $"AddClaimToUser, an error happened : [{addClaimResult.ErrorMessage}]");

            return ServiceResultNoData.Ok();
        }

        public async Task<ServiceResultNoData> ResetUserPassword(ApplicationUser user, string resetCode,
            string password)
        {
            var resetPasswordResult = await _userRepertory.ResetUserPassword(user, resetCode, password);

            if (resetPasswordResult.IsError)
                return ServiceResultNoData.Error(
                    $"ResetUserPassword, an error happened : [{resetPasswordResult.ErrorMessage}]");

            return ServiceResultNoData.FromRepositoryActionResult(resetPasswordResult);
        }

        public async Task<ServiceResult<string>> GetResetPasswordCode(ApplicationUser user)
        {
            var getResetCodeResult = await _userRepertory.GetResetPasswordCode(user);

            if (getResetCodeResult.IsError)
                _logger.LogError($"GetResetPasswordCode, an error happened : [{getResetCodeResult.ErrorMessage}]");

            return ServiceResult<string>.FromRepositoryActionResult(getResetCodeResult);
        }

        public async Task<ServiceResultNoData> RegisterNewUser(string userName, string email,
            string password,
            string firstName,
            string lastName,
            string postalCode,
            string phoneNumber)
        {
            var isEmailAvailable = await _userRepertory.GetUserByEmail(email);

            if (isEmailAvailable.IsOk)
            {
                _logger.LogError($"RegisterNewUser, the email : [{email}] is already in use");
                return ServiceResultNoData.Error($"RegisterNewUser, the email : [{email}] is already in use");
            }

            if (isEmailAvailable.IsError)
            {
                _logger.LogError($"RegisterNewUser,  an error happened in CreateNewUser : [{isEmailAvailable.ErrorMessage}]");
                return ServiceResultNoData.Error(isEmailAvailable.ErrorMessage);
            }

            var user = new ApplicationUser
            {
                UserName = userName,
                NormalizedUserName = userName.ToUpper(),
                Email = email,
                NormalizedEmail = email.ToUpper(),
                PostalCode = postalCode,
                FirstName = firstName,
                LastName = lastName,
                PhoneNumber = phoneNumber,
                AcceptedTerms = true,
                IsEnable = true
            };

            var userCreateResult = await _userRepertory.CreateNewUser(user, password);

            if (userCreateResult.IsError)
            {
                _logger.LogError(
                    $"RegisterNewUser, an error happened in CreateNewUser : [{userCreateResult.ErrorMessage}]");
                return ServiceResultNoData.Error(userCreateResult.ErrorMessage);
            }

            var roleResult = await _userRepertory.AddUserToRole(user, SystemRoles.CustomerAccount);

            if (roleResult.IsError)
            {
                _logger.LogError($"RegisterNewUser, an error happened in AddUserToRole : [{roleResult.ErrorMessage}]");
                return ServiceResultNoData.Error(roleResult.ErrorMessage);
            }

            if (string.IsNullOrEmpty(firstName) == false)
            {
                var addClaimResult = await _userRepertory.AddOrUpdateClaimToUser(user, new Claim(JwtClaimTypes.GivenName, firstName));

                if (addClaimResult.IsError)
                {
                    _logger.LogError($"RegisterNewUser, an error happened in AddOrUpdateClaimToUser : [{addClaimResult.ErrorMessage}]");
                    return ServiceResultNoData.Error(addClaimResult.ErrorMessage);
                }
            }

            if (string.IsNullOrEmpty(lastName) == false)
            {
                var addClaimResult = await _userRepertory.AddOrUpdateClaimToUser(user, new Claim(JwtClaimTypes.FamilyName, lastName));

                if (addClaimResult.IsError)
                {
                    _logger.LogError($"RegisterNewUser, an error happened in AddOrUpdateClaimToUser : [{addClaimResult.ErrorMessage}]");
                    return ServiceResultNoData.Error(addClaimResult.ErrorMessage);
                }
            }

            if (string.IsNullOrEmpty(postalCode) == false)
            {
                var addClaimResult = await _userRepertory.AddOrUpdateClaimToUser(user, new Claim(CustomJwtClaimTypes.PostalCode, postalCode));

                if (addClaimResult.IsError)
                {
                    _logger.LogError($"RegisterNewUser, an error happened in AddOrUpdateClaimToUser : [{addClaimResult.ErrorMessage}]");
                    return ServiceResultNoData.Error(addClaimResult.ErrorMessage);
                }
            }

            return ServiceResultNoData.Ok();
        }

        public async Task<ServiceResult<EmailQueryResponse>> GetUserEmailListByUserIds(
            GetUserEmailListRequest getUserList)
        {
            var userEmailObject = new EmailQueryResponse
            {
                Results = new List<NameAndEmail>(getUserList.UserIds.Count)
            };

            foreach (var userId in getUserList.UserIds)
            {
                var getUserResult = await _userRepertory.GetUserById(userId);

                if (getUserResult.IsNotFound)
                {
                    _logger.LogWarning(
                        $"GetUserEmailListByUserIds, a not found happened : [{getUserResult.ErrorMessage}]");
                    continue;
                }
                else if (getUserResult.IsError)
                {
                    _logger.LogError($"GetUserEmailListByUserIds, an error happened : [{getUserResult.ErrorMessage}]");
                    return ServiceResult<EmailQueryResponse>.Error(getUserResult.ErrorMessage);
                }

                var userInfos = new NameAndEmail
                {
                    UserId = userId,
                    Name = getUserResult.Entity.UserName,
                    Email = getUserResult.Entity.Email,
                    IsEmailVerified = getUserResult.Entity.EmailConfirmed
                };

                userEmailObject.Results.Add(userInfos);
            }

            return ServiceResult<EmailQueryResponse>.Ok(userEmailObject);
        }

        public async Task<ServiceResult<UserInfos>> GetUserInfosByUserId(string userId)
        {
            var getUserResult = await _userRepertory.GetUserById(userId);

            if (getUserResult.IsNotFound)
            {
                _logger.LogWarning($"GetUserInfosByUserId, no user found for the user id : [{userId}]");
                return ServiceResult<UserInfos>.NotFound(getUserResult.ErrorMessage);
            }

            if (getUserResult.IsError)
            {
                _logger.LogError(
                    $"GetUserInfosByUserId, an error happened in GetUserById : [{getUserResult.ErrorMessage}]");
                return ServiceResult<UserInfos>.Error(getUserResult.ErrorMessage);
            }

            var userClaims = await _userRepertory.GetUserClaims(getUserResult.Entity);

            if (userClaims.IsError)
            {
                _logger.LogError(
                    $"GetUserInfosByUserId, an error happened in GetUserClaims : [{userClaims.ErrorMessage}]");
                return ServiceResult<UserInfos>.Error(userClaims.ErrorMessage);
            }

            var userInfos = new UserInfos
            {
                UserId = getUserResult.Entity.Id,
                UserName = getUserResult.Entity.UserName,
                Email = getUserResult.Entity.Email,
                LastName = getUserResult.Entity.LastName,
                FirstName = getUserResult.Entity.FirstName,
                StoreId = getUserResult.Entity.StoreId,
                ConfirmedEmail = getUserResult.Entity.EmailConfirmed,
                RegistrationDate = getUserResult.Entity.RegistrationDate,
                IsEnable = getUserResult.Entity.IsEnable,
                PostalCode = getUserResult.Entity.PostalCode,
                PhoneNumber = getUserResult.Entity.PhoneNumber,
                UrlProfile = getUserResult.Entity.Url,
                PokePayUserId = getUserResult.Entity.PokePayUserId
            };
            
            return ServiceResult<UserInfos>.Ok(userInfos);
        }

        public async Task<ServiceResult<PagedList<UserSearchInfos>>> SearchUser(IEnumerable<string> searchValue,
            CancellationToken ct,
            int pageNumber = 1,
            string urlToReturn = null,
            AuthorizationWeight authorizationWeight = AuthorizationWeight.Standard)
        {
            var searchUsersResult = await _userRepertory.SearchUserByValue(searchValue, ct);

            if (searchUsersResult.IsError)
            {
                _logger.LogError($"SearchUser, an error happened : [{searchUsersResult.ErrorMessage}]");
                return ServiceResult<PagedList<UserSearchInfos>>.Error(searchUsersResult.ErrorMessage);
            }

            var listUser = new List<UserSearchInfos>();

            //todo update stored procedure for first and last name
            if (authorizationWeight == AuthorizationWeight.SuperAdmin)
            {
                listUser.AddRange(from user
                        in searchUsersResult.Entity
                                  where user.UserName.Contains(SystemRoles.SuperAdminAccount) == false
                                  select UserSearchInfos.Create(user.Id, user.UserName, user.Email,
                                      user.FirstName, user.LastName, string.Empty, 
                                      user.UserRoles, user.PostalCode, user.IsEnable, user.PhoneNumber, user.RegistrationDate));
            }
            else
            {
                listUser.AddRange(from user
                        in searchUsersResult.Entity
                                  where user.UserRoles.Contains(SystemRoles.AdminAccount) == false &&
                                        user.UserRoles.Contains(SystemRoles.SuperAdminAccount) == false
                                  select UserSearchInfos.Create(user.Id, user.UserName, user.Email,
                                      user.FirstName, user.LastName, string.Empty,
                                      user.UserRoles, user.PostalCode, user.IsEnable, user.PhoneNumber, user.RegistrationDate));
            }

            listUser = listUser.OrderBy(x => x.UserName).ToList();

            var pagedList = PagedList<UserSearchInfos>.Create(listUser, pageNumber, ConstantValues.UserPerPage,
                urlToReturn ?? GlobalSettings.GetApiCallUrl());

            return ServiceResult<PagedList<UserSearchInfos>>.Ok(pagedList);
        }

        public async Task<ServiceResult<PagedList<UserSearchInfos>>> GetAllUsers(int pageNumber,
            CancellationToken ct)
        {
            var getUsersListResult = await _userRepertory.GetAllUsers(ct);

            if (getUsersListResult.IsError)
            {
                _logger.LogError($"GetAllUsers, an error happened : [{getUsersListResult.ErrorMessage}]");
                return ServiceResult<PagedList<UserSearchInfos>>.Error(getUsersListResult.ErrorMessage);
            }

            var listUser = (from user
                    in getUsersListResult.Entity
                            where user.UserRoles != SystemRoles.AdminAccount &&
                                  user.UserRoles != SystemRoles.SuperAdminAccount
                            select UserSearchInfos.Create(user.Id, user.UserName, user.Email,
                                user.FirstName, user.LastName, string.Empty,
                                user.UserRoles, user.PostalCode, user.IsEnable, user.PhoneNumber, user.RegistrationDate)).ToList();

            listUser = listUser.OrderBy(x => x.UserName).ToList();

            var pagedList = PagedList<UserSearchInfos>.Create(listUser, pageNumber, ConstantValues.UserPerPage,
                ConstantValues.UserPageUrl);

            return ServiceResult<PagedList<UserSearchInfos>>.Ok(pagedList);
        }

        public async Task<ServiceResult<PagedList<UserSearchInfos>>> GetAllAppUser(int pageNumber)
        {
            var getStoreManagerListResult = await _userRepertory.GetAllAppUser();

            if (getStoreManagerListResult.IsError)
            {
                _logger.LogError($"GetAllAppUser, an error happened : [{getStoreManagerListResult.ErrorMessage}]");
                return ServiceResult<PagedList<UserSearchInfos>>.Error(getStoreManagerListResult.ErrorMessage);
            }

            var listUser = (from user
                    in getStoreManagerListResult.Entity
                select UserSearchInfos.Create(user.Id, user.UserName, user.Email,
                    user.FirstName, user.LastName, user.StoreId, SystemRoles.CustomerAccount, user.PostalCode, user.IsEnable, user.PhoneNumber, user.RegistrationDate)).ToList();

            listUser = listUser.OrderBy(x => x.UserName).ToList();

            var pagedList = PagedList<UserSearchInfos>.Create(listUser, pageNumber, ConstantValues.UserPerPage,
                ConstantValues.UserPageUrl);

            return ServiceResult<PagedList<UserSearchInfos>>.Ok(pagedList);
        }

        public async Task<ServiceResult<PagedList<UserSearchInfos>>> GetAllEumoAdmin(int pageNumber)
        {
            var getStoreManagerListResult = await _userRepertory.GetAllEumoAdmin();

            if (getStoreManagerListResult.IsError)
            {
                _logger.LogError($"GetAllEumoAdmin, an error happened : [{getStoreManagerListResult.ErrorMessage}]");
                return ServiceResult<PagedList<UserSearchInfos>>.Error(getStoreManagerListResult.ErrorMessage);
            }

            var listUser = (from user
                    in getStoreManagerListResult.Entity
                select UserSearchInfos.Create(user.Id, user.UserName, user.Email,
                    user.FirstName, user.LastName, user.StoreId, SystemRoles.AdminAccount, user.PostalCode, user.IsEnable, user.PhoneNumber, user.RegistrationDate)).ToList();

            listUser = listUser.OrderBy(x => x.UserName).ToList();

            var pagedList = PagedList<UserSearchInfos>.Create(listUser, pageNumber, ConstantValues.UserPerPage,
                ConstantValues.UserPageUrl);

            return ServiceResult<PagedList<UserSearchInfos>>.Ok(pagedList);
        }
        
        public async Task<ServiceResult<PagedList<UserSearchInfos>>> GetAllStoreManager(int pageNumber)
        {
            var getStoreManagerListResult = await _userRepertory.GetAllStoreManagers();

            if (getStoreManagerListResult.IsError)
            {
                _logger.LogError($"GetAllStoreManager, an error happened : [{getStoreManagerListResult.ErrorMessage}]");
                return ServiceResult<PagedList<UserSearchInfos>>.Error(getStoreManagerListResult.ErrorMessage);
            }

            var listUser = (from user
                    in getStoreManagerListResult.Entity
                select UserSearchInfos.Create(user.Id, user.UserName, user.Email,
                    user.FirstName, user.LastName, user.StoreId, SystemRoles.StoreManager, user.PostalCode, user.IsEnable, user.PhoneNumber, user.RegistrationDate)).ToList();

            listUser = listUser.OrderBy(x => x.UserName).ToList();

            var pagedList = PagedList<UserSearchInfos>.Create(listUser, pageNumber, ConstantValues.UserPerPage,
                ConstantValues.UserPageUrl);

            return ServiceResult<PagedList<UserSearchInfos>>.Ok(pagedList);
        }

        public async Task<ServiceResult<PagedList<UserSearchInfos>>> GetAllStoreManagerByStoreId(int pageNumber,
            string storeId)
        {
            var getStoreManagerListResult = await _userRepertory.GetAllStoreManagers();

            if (getStoreManagerListResult.IsError)
            {
                _logger.LogError($"GetAllStoreManagerByStoreId, an error happened : [{getStoreManagerListResult.ErrorMessage}]");
                return ServiceResult<PagedList<UserSearchInfos>>.Error(getStoreManagerListResult.ErrorMessage);
            }

            var listUser = (from user
                    in getStoreManagerListResult.Entity
                where user.StoreId == storeId
                select UserSearchInfos.Create(user.Id, user.UserName, user.Email,
                    user.FirstName, user.LastName, user.StoreId, SystemRoles.StoreManager, user.PostalCode, user.IsEnable, user.PhoneNumber, user.RegistrationDate)).ToList();

            listUser = listUser.OrderBy(x => x.UserName).ToList();

            var pagedList = PagedList<UserSearchInfos>.Create(listUser, pageNumber, ConstantValues.UserPerPage,
                ConstantValues.UserPageUrl);

            return ServiceResult<PagedList<UserSearchInfos>>.Ok(pagedList);
        }

        public async Task<ServiceResult<string>> GetEmailVerificationToken(ApplicationUser user)
        {
            var getResetCodeResult = await _userRepertory.GetEmailVerificationToken(user);

            if (getResetCodeResult.IsError)
                _logger.LogError($"GetEmailVerificationToken, an error happened : [{getResetCodeResult.ErrorMessage}]");

            return ServiceResult<string>.FromRepositoryActionResult(getResetCodeResult);
        }

        public async Task<ServiceResultNoData> ConfirmUserEmail(string userId, string emailToken)
        {
            var getUserResult = await _userRepertory.GetUserById(userId);

            if (getUserResult.IsError)
            {
                _logger.LogError(
                    $"ConfirmUserEmail, an error happened in GetUserById : [{getUserResult.ErrorMessage}], for userId : [{userId}]");
                return ServiceResultNoData.Error(getUserResult.ErrorMessage);
            }

            var confirmUserEmailResult = await _userRepertory.ConfirmUserEmail(getUserResult.Entity, emailToken);

            if (confirmUserEmailResult.IsError)
                _logger.LogError(
                    $"ConfirmUserEmail, an error happened in ConfirmUserEmail : [{confirmUserEmailResult.ErrorMessage}]");

            return ServiceResultNoData.FromRepositoryActionResult(confirmUserEmailResult);
        }

        public async Task<ServiceResultNoData> ChangeUserEmail(string userId, string newEmail)
        {
            if (string.IsNullOrEmpty(newEmail))
            {
                _logger.LogError(
                    $"ChangeUserEmail, an error happened newEmail was null or empty : [{newEmail}]");
                return ServiceResultNoData.Error("newEmail was null or empty");
            }

            var getUserResult = await _userRepertory.GetUserById(userId);

            if (getUserResult.IsError)
            {
                _logger.LogError(
                    $"ChangeUserEmail, an error happened in GetUserById : [{getUserResult.ErrorMessage}], for userId : [{userId}]");
                return ServiceResultNoData.Error(getUserResult.ErrorMessage);
            }

            if (getUserResult.IsNotFound)
            {
                _logger.LogWarning($"ChangeUserEmail, the user with id : [{userId}] could not be found");
                return ServiceResultNoData.NotFound(getUserResult.ErrorMessage);
            }

            var getEmailTokenResult = await _userRepertory.GetChangeUserEmailToken(getUserResult.Entity, newEmail);

            if (getEmailTokenResult.IsError)
            {
                _logger.LogError(
                    $"ChangeUserEmail, an error happened in GetChangeUserEmailToken : [{getEmailTokenResult.ErrorMessage}]");
                return ServiceResultNoData.Error(getEmailTokenResult.ErrorMessage);
            }

            var emailChangeResult =
                await _userRepertory.ChangeUserEmail(getUserResult.Entity, newEmail, getEmailTokenResult.Entity);

            if (emailChangeResult.IsError)
                _logger.LogError(
                    $"ChangeUserEmail, an error happened in ChangeUserEmail : [{emailChangeResult.ErrorMessage}]");

            return ServiceResultNoData.FromRepositoryActionResult(emailChangeResult);
        }

        public async Task<ServiceResultNoData> SetPokePayUserId(string userId, string pokePayUserId, CancellationToken ct, bool isUpdate = false)
        {
            var result = await _userRepertory.SetPokePayUserId(userId, pokePayUserId, ct , isUpdate);

            if (result.IsError)
            {
                _logger.LogError(
                    $"GetUsersForUserIdList, an error happened error message = [{result.ErrorMessage}]");
                return ServiceResultNoData.Error(result.ErrorMessage);
            }
            else if (result.IsNotFound)
            {
                _logger.LogWarning($"SetPokePayUserId, a not found happened with message : [{result.ErrorMessage}]");
                return ServiceResultNoData.NotFound($"SetPokePayUserId, a not found happened with message : [{result.ErrorMessage}]");
            }

            return ServiceResultNoData.Ok();
        }

        public async Task<ServiceResult<string>> GetPokePayUserIdByEmail(string email, CancellationToken ct)
        {
            var result = await _userRepertory.GetPokePayUserIdByEmail(email , ct);

            if (result.IsError)
            {
                _logger.LogError(
                    $"GetUsersForUserIdList, an error happened error message = [{result.ErrorMessage}]");
                return ServiceResult<string>.Error(result.ErrorMessage);
            }
            else if (result.IsNotFound)
            {
                _logger.LogWarning($"GetPokePayUserIdByEmail, a not found happened with message : [{result.ErrorMessage}]");
                return ServiceResult<string>.NotFound($"GetPokePayUserIdByEmail, a not found happened with message : [{result.ErrorMessage}]");
            }

            return ServiceResult<string>.Ok(result.Entity);
        }

        public async Task<ServiceResult<string>> GetPokePayUserId(string userId, CancellationToken ct)
        {
            var result = await _userRepertory.GetPokePayUserIdByUserId(userId, ct);

            if (result.IsError)
            {
                _logger.LogError(
                    $"GetPokePayUserId, an error happened error message = [{result.ErrorMessage}]");
                return ServiceResult<string>.Error(result.ErrorMessage);
            }
            else if (result.IsNotFound)
            {
                _logger.LogWarning($"GetPokePayUserId, a not found happened with message : [{result.ErrorMessage}]");
                return ServiceResult<string>.NotFound($"GetPokePayUserId, a not found happened with message : [{result.ErrorMessage}]");
            }

            return ServiceResult<string>.Ok(result.Entity);
        }


        public async Task<ServiceResultNoData> ChangeUserInfosForAdmin(string userId, AdminUpdateUserInfosRequest newInfosRequest)
        {
            var getUserResult = await _userRepertory.GetUserById(userId);

            if (getUserResult.IsError)
            {
                _logger.LogError(
                    $"ChangeUserInfosForAdmin, an error happened in GetUserById : [{getUserResult.ErrorMessage}], for userId : [{userId}]");
                return ServiceResultNoData.Error(getUserResult.ErrorMessage);
            }

            if (getUserResult.IsNotFound)
            {
                _logger.LogWarning($"ChangeUserInfosForAdmin, the user with id : [{userId}] could not be found");
                return ServiceResultNoData.NotFound(getUserResult.ErrorMessage);
            }

            var doUserNeedUpdate = false;

            if (string.IsNullOrEmpty(newInfosRequest.UserName) == false)
            {

                var isUserNameFree = await _userRepertory.GetUserByName(newInfosRequest.UserName);
                if (isUserNameFree.IsError)
                {
                    _logger.LogError($"ChangeUserInfos, an error happened in GetUserByName : [{getUserResult.ErrorMessage}], for GetUserByName : [{newInfosRequest.UserName}]");
                    return ServiceResultNoData.NotFound(getUserResult.ErrorMessage);
                }
                else if (isUserNameFree.IsOk)
                {
                    _logger.LogWarning($"ChangeUserInfos, userName [{newInfosRequest.UserName}] is not available");
                    return ServiceResultNoData.Conflict($"UserName [{newInfosRequest.UserName}] is not available");
                }

                doUserNeedUpdate = true;
                getUserResult.Entity.UserName = newInfosRequest.UserName;
            }

            if (string.IsNullOrEmpty(newInfosRequest.Email) == false)
            {
                doUserNeedUpdate = true;
                getUserResult.Entity.Email = newInfosRequest.Email;
                getUserResult.Entity.EmailConfirmed = false;
            }

            if (string.IsNullOrEmpty(newInfosRequest.PhoneNumber) == false)
            {
                doUserNeedUpdate = true;
                getUserResult.Entity.PhoneNumber = newInfosRequest.PhoneNumber;
            }

            if (string.IsNullOrEmpty(newInfosRequest.UrlProfile) == false)
            {
                doUserNeedUpdate = true;
                getUserResult.Entity.Url = newInfosRequest.UrlProfile;
            }

            if (string.IsNullOrEmpty(newInfosRequest.PostalCode) == false)
            {
                doUserNeedUpdate = true;
                getUserResult.Entity.PostalCode = newInfosRequest.PostalCode;
            }

            if (string.IsNullOrEmpty(newInfosRequest.StoreId) == false)
            {
                doUserNeedUpdate = true;
                getUserResult.Entity.StoreId = newInfosRequest.StoreId;

                var claimUpdateResult = await _userRepertory.AddOrUpdateClaimToUser(getUserResult.Entity,
                    new Claim(CustomJwtClaimTypes.StoreId, newInfosRequest.StoreId));
                if (claimUpdateResult.IsError)
                {
                    _logger.LogError(
                        $"ChangeUserInfosForAdmin, an error happened in AddOrUpdateClaimToUser : [{claimUpdateResult.ErrorMessage}], for userId : [{userId}]");
                    return ServiceResultNoData.Error(claimUpdateResult.ErrorMessage);
                }
            }

            if (string.IsNullOrEmpty(newInfosRequest.Password) == false)
            {
                var getResetPasswordTokenResult = await GetResetPasswordCode(getUserResult.Entity);

                if (getResetPasswordTokenResult.IsError)
                {
                    _logger.LogError($"ChangeUserInfosForAdmin, an error happened for the userId : [{userId}] : error message = [{getResetPasswordTokenResult.ErrorMessage}]");
                    return ServiceResultNoData.Error(getResetPasswordTokenResult.ErrorMessage);
                }

                var resetPasswordResult = await ResetUserPassword(getUserResult.Entity,
                    getResetPasswordTokenResult.Data,
                    newInfosRequest.Password);

                if (resetPasswordResult.IsError)
                {
                    _logger.LogError($"ChangeUserInfosForAdmin, an error happened when reseting password for the userId : [{userId}] : error message = [{resetPasswordResult.ErrorMessage}]");
                    return ServiceResultNoData.Error(resetPasswordResult.ErrorMessage);
                }
            }

            if (string.IsNullOrEmpty(newInfosRequest.FirstName) == false)
            {
                doUserNeedUpdate = true;
                getUserResult.Entity.FirstName = newInfosRequest.FirstName;

                var claimUpdateResult = await _userRepertory.AddOrUpdateClaimToUser(getUserResult.Entity,
                    new Claim(JwtClaimTypes.GivenName, newInfosRequest.FirstName));

                if (claimUpdateResult.IsError)
                {
                    _logger.LogError(
                        $"ChangeUserInfosForAdmin, an error happened in AddOrUpdateClaimToUser : [{claimUpdateResult.ErrorMessage}], for userId : [{userId}]");
                    return ServiceResultNoData.Error(claimUpdateResult.ErrorMessage);
                }
            }

            if (string.IsNullOrEmpty(newInfosRequest.LastName) == false)
            {
                doUserNeedUpdate = true;
                getUserResult.Entity.LastName = newInfosRequest.LastName;

                var claimUpdateResult = await _userRepertory.AddOrUpdateClaimToUser(getUserResult.Entity,
                    new Claim(JwtClaimTypes.FamilyName, newInfosRequest.LastName));

                if (claimUpdateResult.IsError)
                {
                    _logger.LogError(
                        $"ChangeUserInfosForAdmin, an error happened in AddOrUpdateClaimToUser : [{claimUpdateResult.ErrorMessage}], for userId : [{userId}]");
                    return ServiceResultNoData.Error(claimUpdateResult.ErrorMessage);
                }
            }

            if (doUserNeedUpdate == true)
            {
                var updateUser = await _userRepertory.UpdateUserAsync(getUserResult.Entity);

                if (updateUser.IsError)
                {
                    _logger.LogError(
                        $"ChangeUserInfosForAdmin, an error happened in UpdateUserAsync : [{updateUser.ErrorMessage}], for userId : [{userId}]");
                    return ServiceResultNoData.Error(updateUser.ErrorMessage);
                }
            }

            return ServiceResultNoData.Ok();
        }


        public async Task<ServiceResultNoData> ChangeUserInfos(string userId, UpdateUserInfosRequest newInfosRequest)
        {
            var getUserResult = await _userRepertory.GetUserById(userId);

            if (getUserResult.IsError)
            {
                _logger.LogError(
                    $"ChangeUserInfos, an error happened in GetUserById : [{getUserResult.ErrorMessage}], for userId : [{userId}]");
                return ServiceResultNoData.Error(getUserResult.ErrorMessage);
            }

            if (getUserResult.IsNotFound)
            {
                _logger.LogWarning($"ChangeUserInfos, the user with id : [{userId}] could not be found");
                return ServiceResultNoData.NotFound(getUserResult.ErrorMessage);
            }

            var doUserNeedUpdate = false;

            if (string.IsNullOrEmpty(newInfosRequest.UserName) == false)
            {
                var isUserNameFree = await _userRepertory.GetUserByName(newInfosRequest.UserName);
                
                if (isUserNameFree.IsError)
                {
                    _logger.LogError($"ChangeUserInfos, an error happened in GetUserById : [{getUserResult.ErrorMessage}], for userId : [{userId}]");
                    return ServiceResultNoData.NotFound(getUserResult.ErrorMessage);
                }
                else if (isUserNameFree.IsOk)
                {
                    _logger.LogWarning($"ChangeUserInfos, userName [{newInfosRequest.UserName}] is not available");
                    return ServiceResultNoData.Conflict($"UserName [{newInfosRequest.UserName}] is not available");
                }

                doUserNeedUpdate = true;
                getUserResult.Entity.UserName = newInfosRequest.UserName;
            }

            if (string.IsNullOrEmpty(newInfosRequest.PhoneNumber) == false)
            {
                doUserNeedUpdate = true;
                getUserResult.Entity.PhoneNumber = newInfosRequest.PhoneNumber;
            }

            if (string.IsNullOrEmpty(newInfosRequest.UrlProfile) == false)
            {
                doUserNeedUpdate = true;
                getUserResult.Entity.Url = newInfosRequest.UrlProfile;
            }

            if (string.IsNullOrEmpty(newInfosRequest.FirstName) == false)
            {
                doUserNeedUpdate = true;
                getUserResult.Entity.FirstName = newInfosRequest.FirstName;

                var claimUpdateResult = await _userRepertory.AddOrUpdateClaimToUser(getUserResult.Entity,
                    new Claim(JwtClaimTypes.GivenName, newInfosRequest.FirstName));

                if (claimUpdateResult.IsError)
                {
                    _logger.LogError(
                        $"ChangeStoreManagerInfos, an error happened in AddOrUpdateClaimToUser : [{claimUpdateResult.ErrorMessage}], for userId : [{userId}]");
                    return ServiceResultNoData.Error(claimUpdateResult.ErrorMessage);
                }
            }

            if (string.IsNullOrEmpty(newInfosRequest.LastName) == false)
            {
                doUserNeedUpdate = true;
                getUserResult.Entity.LastName = newInfosRequest.LastName;

                var claimUpdateResult = await _userRepertory.AddOrUpdateClaimToUser(getUserResult.Entity,
                    new Claim(JwtClaimTypes.FamilyName, newInfosRequest.LastName));

                if (claimUpdateResult.IsError)
                {
                    _logger.LogError(
                        $"ChangeUserInfos, an error happened in AddOrUpdateClaimToUser : [{claimUpdateResult.ErrorMessage}], for userId : [{userId}]");
                    return ServiceResultNoData.Error(claimUpdateResult.ErrorMessage);
                }
            }

            if (doUserNeedUpdate == true)
            {
                var updateUser = await _userRepertory.UpdateUserAsync(getUserResult.Entity);

                if (updateUser.IsError)
                {
                    _logger.LogError(
                        $"ChangeUserInfos, an error happened in UpdateUserAsync : [{updateUser.ErrorMessage}], for userId : [{userId}]");
                    return ServiceResultNoData.Error(updateUser.ErrorMessage);
                }
            }

            return ServiceResultNoData.Ok();
        }

        public async Task<ServiceResultNoData> ChangeStoreManagerInfos(string userId, string storeId, UpdateStoreManagerRequest newInfosRequest)
        {
            var getUserResult = await _userRepertory.GetUserById(userId);

            if (getUserResult.IsError)
            {
                _logger.LogError(
                    $"ChangeStoreManagerInfos, an error happened in GetUserById : [{getUserResult.ErrorMessage}], for userId : [{userId}]");
                return ServiceResultNoData.Error(getUserResult.ErrorMessage);
            }

            if (getUserResult.IsNotFound)
            {
                _logger.LogWarning($"ChangeStoreManagerInfos, the user with id : [{userId}] could not be found");
                return ServiceResultNoData.NotFound(getUserResult.ErrorMessage);
            }

            if (getUserResult.Entity.StoreId != storeId)
            {
                _logger.LogWarning($"ChangeStoreManagerInfos, the user StoreID : [{getUserResult.Entity.StoreId}] does not match the called storeId [{storeId}]");
                return ServiceResultNoData.Conflict($"ChangeStoreManagerInfos, the user StoreID : [{getUserResult.Entity.StoreId}] does not match the called storeId [{storeId}]");
            }

            var doUserNeedUpdate = false;

            if (string.IsNullOrEmpty(newInfosRequest.UserName) == false)
            {
                doUserNeedUpdate = true;
                getUserResult.Entity.UserName = newInfosRequest.UserName;
            }

            if (string.IsNullOrEmpty(newInfosRequest.Email) == false)
            {
                doUserNeedUpdate = true;
                getUserResult.Entity.Email = newInfosRequest.Email;
                getUserResult.Entity.EmailConfirmed = false;
            }

            if (string.IsNullOrEmpty(newInfosRequest.UrlProfile) == false)
            {
                doUserNeedUpdate = true;
                getUserResult.Entity.Url = newInfosRequest.UrlProfile;
            }

            if (string.IsNullOrEmpty(newInfosRequest.Password) == false)
            {
                var getResetPasswordTokenResult = await GetResetPasswordCode(getUserResult.Entity);

                if (getResetPasswordTokenResult.IsError)
                {
                    _logger.LogError($"ChangeStoreManagerInfos, an error happened for the userId : [{userId}] : error message = [{getResetPasswordTokenResult.ErrorMessage}]");
                    return ServiceResultNoData.Error(getResetPasswordTokenResult.ErrorMessage);
                }

                var resetPasswordResult = await ResetUserPassword(getUserResult.Entity,
                    getResetPasswordTokenResult.Data,
                    newInfosRequest.Password);

                if (resetPasswordResult.IsError)
                {
                    _logger.LogError($"ChangeStoreManagerInfos, an error happened when reseting password for the userId : [{userId}] : error message = [{resetPasswordResult.ErrorMessage}]");
                    return ServiceResultNoData.Error(resetPasswordResult.ErrorMessage);
                }
            }

            if (string.IsNullOrEmpty(newInfosRequest.FirstName) == false)
            {
                doUserNeedUpdate = true;
                getUserResult.Entity.FirstName = newInfosRequest.FirstName;

                var claimUpdateResult = await _userRepertory.AddOrUpdateClaimToUser(getUserResult.Entity,
                    new Claim(JwtClaimTypes.GivenName, newInfosRequest.FirstName));

                if (claimUpdateResult.IsError)
                {
                    _logger.LogError(
                        $"ChangeStoreManagerInfos, an error happened in AddOrUpdateClaimToUser : [{claimUpdateResult.ErrorMessage}], for userId : [{userId}]");
                    return ServiceResultNoData.Error(claimUpdateResult.ErrorMessage);
                }
            }

            if (string.IsNullOrEmpty(newInfosRequest.LastName) == false)
            {
                doUserNeedUpdate = true;
                getUserResult.Entity.LastName = newInfosRequest.LastName;

                var claimUpdateResult = await _userRepertory.AddOrUpdateClaimToUser(getUserResult.Entity,
                    new Claim(JwtClaimTypes.FamilyName, newInfosRequest.LastName));

                if (claimUpdateResult.IsError)
                {
                    _logger.LogError(
                        $"ChangeStoreManagerInfos, an error happened in AddOrUpdateClaimToUser : [{claimUpdateResult.ErrorMessage}], for userId : [{userId}]");
                    return ServiceResultNoData.Error(claimUpdateResult.ErrorMessage);
                }
            }

            if (doUserNeedUpdate == true)
            {
                var updateUser = await _userRepertory.UpdateUserAsync(getUserResult.Entity);

                if (updateUser.IsError)
                {
                    _logger.LogError(
                        $"ChangeStoreManagerInfos, an error happened in UpdateUserAsync : [{updateUser.ErrorMessage}], for userId : [{userId}]");
                    return ServiceResultNoData.Error(updateUser.ErrorMessage);
                }
            }
            
            return ServiceResultNoData.Ok();
        }

        //todo this is usable because userName is set to be the email by default
        //if this change you need to change this 
        public async Task<ServiceResultNoData> SendConfirmationEmail(string userName, string confirmationUrl)
        {
            var getUserResult = await _userRepertory.GetUserByName(userName);

            if (getUserResult.IsNotFound)
            {
                _logger.LogWarning($"SendConfirmationEmail, user not found for the user name : [{userName}]");
                return ServiceResultNoData.NotFound(getUserResult.ErrorMessage);
            }

            if (getUserResult.IsOk)
            {
                var sendEmailResult = await _emailService.SendEmailAsync(getUserResult.Entity.Email,
                    getUserResult.Entity.UserName,
                    _confirmEmailTemplateId, confirmationUrl);

                if (sendEmailResult.IsOk)
                    return ServiceResultNoData.Ok();

                _logger.LogError(
                    $"SendConfirmationEmail, an error happened in SendEmailAsync : {sendEmailResult.ErrorMessage}");
                return ServiceResultNoData.Error(sendEmailResult.ErrorMessage);
            }

            _logger.LogError(
                $"SendConfirmationEmail, an error happened in GetUserByName : [{getUserResult.ErrorMessage}], for userName : [{userName}]");
            return ServiceResultNoData.Error(getUserResult.ErrorMessage);
        }
        
        public async Task<ServiceResultNoData> ResetPokepayId(string userId, CancellationToken ct)
        {
            var result = await _userRepertory.ResetPokePayUserId(userId, ct);
            if (result.IsError)
            {
                _logger.LogError(
                    $"ResetPokepayId, an error happened error message = [{result.ErrorMessage}]");
                return ServiceResultNoData.Error(result.ErrorMessage);
            }
            else if (result.IsNotFound)
            {
                _logger.LogWarning($"ResetPokepayId, a not found happened with message : [{result.ErrorMessage}]");
                return ServiceResultNoData.NotFound($"ResetPokepayId, a not found happened with message : [{result.ErrorMessage}]");
            }

            return ServiceResultNoData.Ok();
        }   

        public async Task<ServiceResultNoData> SendResetPasswordEmail(string userName, string confirmationUrl)
        {
            var getUserResult = await _userRepertory.GetUserByName(userName);

            if (getUserResult.IsNotFound)
            {
                _logger.LogWarning($"SendResetPasswordEmail, user not found for the user name : [{userName}]");
                return ServiceResultNoData.NotFound(getUserResult.ErrorMessage);
            }

            if (getUserResult.IsOk)
            {
                var sendEmailResult = await _emailService.SendEmailAsync(getUserResult.Entity.Email,
                    getUserResult.Entity.UserName,
                    _resetPasswordTemplateId,
                    confirmationUrl);

                if (sendEmailResult.IsOk)
                    return ServiceResultNoData.Ok();

                _logger.LogError(
                    $"SendResetPasswordEmail, an error happened in SendEmailAsync : {sendEmailResult.ErrorMessage}");
                return ServiceResultNoData.Error(sendEmailResult.ErrorMessage);
            }

            _logger.LogError(
                $"SendResetPasswordEmail, an error happened in GetUserByName : [{getUserResult.ErrorMessage}], for userName : [{userName}]");
            return ServiceResultNoData.Error(getUserResult.ErrorMessage);
        }


        public async Task<ServiceResultNoData> RecordLastLoginDate(ApplicationUser user)
        {
            user.LastLoginDate = DateTime.UtcNow;

            var addClaimResult = await _userRepertory.UpdateUserAsync(user);

            if (addClaimResult.IsError)
                _logger.LogError($"RecordLastLoginDate, an error happened : [{addClaimResult.ErrorMessage}]");

            return ServiceResultNoData.FromRepositoryActionResult(addClaimResult);
        }

        //todo this is the Hard delete, use it with precautions
        public async Task<ServiceResultNoData> DeleteUser(string userId)
        {
            var getUserResult = await _userRepertory.GetUserById(userId);

            if (getUserResult.IsNotFound)
                return ServiceResultNoData.NotFound();

            if (getUserResult.IsOk)
            {
                var deleteUserResult = await _userRepertory.DeleteUser(getUserResult.Entity);

                if (deleteUserResult.IsError)
                    _logger.LogError($"DeleteUser, an error happened in DeleteUser: [{deleteUserResult.IsError}]");

                return ServiceResultNoData.FromRepositoryActionResult(deleteUserResult);
            }

            _logger.LogError(
                $"DeleteUser, an error happened in GetUserById : [{getUserResult.IsError}], for userId : [{userId}]");
            return ServiceResultNoData.Error(getUserResult.ErrorMessage);
        }

        public async Task<ServiceResultNoData> SoftDeleteUser(string userId)
        {
            var getUserResult = await _userRepertory.GetUserById(userId);

            if (getUserResult.IsNotFound)
            {
                _logger.LogWarning($"SoftDeleteUser, a not Found happened in GetUserById for userId : [{userId}]");
                return ServiceResultNoData.NotFound(getUserResult.ErrorMessage);
            }

            if (getUserResult.IsError)
            {
                _logger.LogError(
                    $"SoftDeleteUser, an error happened in GetUserById : [{getUserResult.ErrorMessage}], for userId : [{userId}]");
                return ServiceResultNoData.Error(getUserResult.ErrorMessage);
            }

            var getUserClaimsResult = await _userRepertory.GetUserClaims(getUserResult.Entity);

            if (getUserClaimsResult.IsError)
            {
                _logger.LogError(
                    $"SoftDeleteUser, an error happened in GetUserClaims : [{getUserClaimsResult.ErrorMessage}]");
                return ServiceResultNoData.Error(getUserClaimsResult.ErrorMessage);
            }

            var deleteUserClaims =
                await _userRepertory.RemoveUserClaims(getUserResult.Entity, getUserClaimsResult.Entity);

            if (deleteUserClaims.IsError)
            {
                _logger.LogError(
                    $"SoftDeleteUser, an error happened in RemoveUserClaims : [{getUserClaimsResult.ErrorMessage}]");
                return ServiceResultNoData.Error(deleteUserClaims.ErrorMessage);
            }

            var softDeleteUserResult = await _userRepertory.SoftDeleteUser(getUserResult.Entity);

            if (softDeleteUserResult.IsError)
            {
                _logger.LogError(
                    $"SoftDeleteUser,  an error happened in SoftDeleteUser : [{softDeleteUserResult.ErrorMessage}]");
                return ServiceResultNoData.Error(softDeleteUserResult.ErrorMessage);
            }

            getUserResult = await _userRepertory.GetUserById(getUserResult.Entity.Id);

            var getUserRolesResult = await _userRepertory.GetUserRoles(getUserResult.Entity);

            if (getUserRolesResult.IsError)
            {
                _logger.LogError(
                    $"SoftDeleteUser, an error happened in GetUserRoles : [{getUserRolesResult.ErrorMessage}]");
                return ServiceResultNoData.Error(getUserRolesResult.ErrorMessage);
            }

            var removeUserFromRolesResult =
                await _userRepertory.RemoveUserFromRoles(getUserResult.Entity, getUserRolesResult.Entity);

            if (removeUserFromRolesResult.IsError)
            {
                _logger.LogError(
                    $"SoftDeleteUser, an error happened in RemoveUserFromRoles : [{removeUserFromRolesResult.ErrorMessage}]");
                return ServiceResultNoData.Error(removeUserFromRolesResult.ErrorMessage);
            }

            var addDeletedDateClaim = await _userRepertory.AddOrUpdateClaimToUser(getUserResult.Entity,
                new Claim("deleteDate", DateTime.UtcNow.ToString(CultureInfo.InvariantCulture),
                    ClaimValueTypes.DateTime));

            if (addDeletedDateClaim.IsError)
            {
                _logger.LogError(
                    $"SoftDeleteUser, an error happened in AddOrUpdateClaimToUser : [{addDeletedDateClaim.ErrorMessage}]");
                return ServiceResultNoData.Error(addDeletedDateClaim.ErrorMessage);
            }

            return ServiceResultNoData.Ok();
        }

        public async Task<ServiceResult<UserInfos>> RegisterSpecificUser(string userName, string email, string password, string selectedRole)
        {
            if (string.IsNullOrEmpty(selectedRole))
            {
                _logger.LogError("RegisterSpecificUser, an error happened selectedRole was null or empty");
                return ServiceResult<UserInfos>.Error("RegisterSpecificUser, an error happened selectedRole was null or empty");
            }

            var user = new ApplicationUser
            {
                UserName = userName,
                Email = email,
                IsEnable = true
            };
            
            var createUserResult = await _userRepertory.CreateNewUser(user, password);

            if (createUserResult.IsError)
            {
                _logger.LogError(
                    $"RegisterSpecificUser, an error happened in CreateNewUser : [{createUserResult.ErrorMessage}]");
                return ServiceResult<UserInfos>.Error(createUserResult.ErrorMessage);
            }

            var roleResult = await _userRepertory.AddUserToRole(user, selectedRole);

            if (roleResult.IsError)
            {
                _logger.LogError(
                    $"RegisterSpecificUser, an error happened in AddUserToRole : [{roleResult.ErrorMessage}]");
                return ServiceResult<UserInfos>.Error(roleResult.ErrorMessage);
            }

            var createdUser = await _userRepertory.GetUserByEmail(email);

            if (createdUser.IsError)
            {
                _logger.LogError(
                    $"RegisterSpecificUser, an error happened in GetUserByEmail : [{roleResult.ErrorMessage}]");
                return ServiceResult<UserInfos>.Error(createdUser.ErrorMessage);
            }

            return ServiceResult<UserInfos>.Ok(UserMapper.Map(createdUser.Entity));
        }

        public async Task<ServiceResult<UserInfos>> CreateAdminUserAsync(CreateAdminUserRequest request)
        {
            var user = new ApplicationUser
            {
                UserName = request.UserName,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                IsEnable = true
            };

            var createUserResult = await _userRepertory.CreateNewUser(user, request.Password);

            if (createUserResult.IsError)
            {
                _logger.LogError(
                    $"RegisterSpecificUser, an error happened in CreateAdminUserAsync : [{createUserResult.ErrorMessage}]");
                return ServiceResult<UserInfos>.Error(createUserResult.ErrorMessage);
            }
            else if (createUserResult.IsConflict)
            {
                _logger.LogTrace(
                    $"RegisterSpecificUser, a conflict happened in CreateAdminUserAsync : [{createUserResult.ErrorMessage}], with userName [{request.UserName}] and email [{request.Email}]");
                return ServiceResult<UserInfos>.Conflict(createUserResult.ErrorMessage);
            }

            var roleResult = await _userRepertory.AddUserToRole(user, SystemRoles.AdminAccount);

            if (string.IsNullOrEmpty(request.FirstName) == false)
            {
                var addClaimResult = await _userRepertory.AddOrUpdateClaimToUser(user,
                    new Claim(JwtClaimTypes.GivenName, request.FirstName));

                if (addClaimResult.IsError)
                {
                    _logger.LogError($"CreateAdminUserAsync, an error happened in AddOrUpdateClaimToUser : [{addClaimResult.ErrorMessage}]");
                    return ServiceResult<UserInfos>.Error(addClaimResult.ErrorMessage);
                }
            }

            if (string.IsNullOrEmpty(request.LastName) == false)
            {
                var addClaimResult = await _userRepertory.AddOrUpdateClaimToUser(user,
                    new Claim(JwtClaimTypes.FamilyName, request.LastName));

                if (addClaimResult.IsError)
                {
                    _logger.LogError($"CreateAdminUserAsync, an error happened in AddOrUpdateClaimToUser : [{addClaimResult.ErrorMessage}]");
                    return ServiceResult<UserInfos>.Error(addClaimResult.ErrorMessage);
                }
            }

            if (roleResult.IsError)
            {
                _logger.LogError(
                    $"CreateAdminUserAsync, an error happened in AddUserToRole : [{roleResult.ErrorMessage}]");
                return ServiceResult<UserInfos>.Error(roleResult.ErrorMessage);
            }

            var createdUser = await _userRepertory.GetUserByEmail(request.Email);

            if (createdUser.IsError)
            {
                _logger.LogError(
                    $"CreateAdminUserAsync, an error happened in GetUserByEmail : [{roleResult.ErrorMessage}]");
                return ServiceResult<UserInfos>.Error(createdUser.ErrorMessage);
            }

            return ServiceResult<UserInfos>.Ok(UserMapper.Map(createdUser.Entity));
        }

        public async Task<ServiceResult<UserInfos>> CreateStoreManagerAsync(CreateStoreManagerRequest request, string storeId)
        {
            var user = new ApplicationUser
            {
                UserName = request.UserName,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                StoreId = storeId,
                IsEnable = true,
                Url = request.UrlProfile
            };

            var createUserResult = await _userRepertory.CreateNewUser(user, request.Password);

            if (createUserResult.IsError)
            {
                _logger.LogError(
                    $"RegisterSpecificUser, an error happened in CreateNewUser : [{createUserResult.ErrorMessage}]");
                return ServiceResult<UserInfos>.Error(createUserResult.ErrorMessage);
            }
            else if (createUserResult.IsConflict)
            {
                _logger.LogTrace(
                    $"RegisterSpecificUser, a conflict happened in CreateNewUser : [{createUserResult.ErrorMessage}], with userName [{request.UserName}] and email [{request.Email}]");
                return ServiceResult<UserInfos>.Conflict(createUserResult.ErrorMessage);
            }

            var roleResult = await _userRepertory.AddUserToRole(user, SystemRoles.StoreManager);

            if (string.IsNullOrEmpty(request.FirstName) == false)
            {
                var addClaimResult = await _userRepertory.AddOrUpdateClaimToUser(user,
                    new Claim(JwtClaimTypes.GivenName, request.FirstName));

                if (addClaimResult.IsError)
                {
                    _logger.LogError($"CreateAdminUserAsync, an error happened in AddOrUpdateClaimToUser : [{addClaimResult.ErrorMessage}]");
                    return ServiceResult<UserInfos>.Error(addClaimResult.ErrorMessage);
                }
            }

            if (string.IsNullOrEmpty(request.LastName) == false)
            {
                var addClaimResult = await _userRepertory.AddOrUpdateClaimToUser(user,
                    new Claim(JwtClaimTypes.FamilyName, request.LastName));

                if (addClaimResult.IsError)
                {
                    _logger.LogError($"CreateAdminUserAsync, an error happened in AddOrUpdateClaimToUser : [{addClaimResult.ErrorMessage}]");
                    return ServiceResult<UserInfos>.Error(addClaimResult.ErrorMessage);
                }
            }

            if (string.IsNullOrEmpty(storeId) == false)
            {
                var addClaimResult = await _userRepertory.AddOrUpdateClaimToUser(user,
                    new Claim(CustomJwtClaimTypes.StoreId, storeId));

                if (addClaimResult.IsError)
                {
                    _logger.LogError($"CreateAdminUserAsync, an error happened in AddOrUpdateClaimToUser : [{addClaimResult.ErrorMessage}]");
                    return ServiceResult<UserInfos>.Error(addClaimResult.ErrorMessage);
                }
            }

            if (roleResult.IsError)
            {
                _logger.LogError(
                    $"CreateAdminUserAsync, an error happened in AddUserToRole : [{roleResult.ErrorMessage}]");
                return ServiceResult<UserInfos>.Error(roleResult.ErrorMessage);
            }

            var createdUser = await _userRepertory.GetUserByEmail(request.Email);

            if (createdUser.IsError)
            {
                _logger.LogError(
                    $"CreateAdminUserAsync, an error happened in GetUserByEmail : [{roleResult.ErrorMessage}]");
                return ServiceResult<UserInfos>.Error(createdUser.ErrorMessage);
            }

            return ServiceResult<UserInfos>.Ok(UserMapper.Map(createdUser.Entity));
        }


        public async Task<ServiceResult<UserInfos>> CreateStoreManagerAsync(AdminCreateStoreManagerRequest request)
        {
            var user = new ApplicationUser
            {
                UserName = request.UserName,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                StoreId = request.StoreId,
                IsEnable = true,
                Url = request.UrlProfile
            };

            var createUserResult = await _userRepertory.CreateNewUser(user, request.Password);

            if (createUserResult.IsError)
            {
                _logger.LogError(
                    $"RegisterSpecificUser, an error happened in CreateNewUser : [{createUserResult.ErrorMessage}]");
                return ServiceResult<UserInfos>.Error(createUserResult.ErrorMessage);
            }
            else if (createUserResult.IsConflict)
            {
                _logger.LogTrace(
                    $"RegisterSpecificUser, a conflict happened in CreateNewUser : [{createUserResult.ErrorMessage}], with userName [{request.UserName}] and email [{request.Email}]");
                return ServiceResult<UserInfos>.Conflict(createUserResult.ErrorMessage);
            }

            var roleResult = await _userRepertory.AddUserToRole(user, SystemRoles.StoreManager);

            if (string.IsNullOrEmpty(request.FirstName) == false)
            {
                var addClaimResult = await _userRepertory.AddOrUpdateClaimToUser(user,
                    new Claim(JwtClaimTypes.GivenName, request.FirstName));

                if (addClaimResult.IsError)
                {
                    _logger.LogError($"CreateAdminUserAsync, an error happened in AddOrUpdateClaimToUser : [{addClaimResult.ErrorMessage}]");
                    return ServiceResult<UserInfos>.Error(addClaimResult.ErrorMessage);
                }
            }

            if (string.IsNullOrEmpty(request.LastName) == false)
            {
                var addClaimResult = await _userRepertory.AddOrUpdateClaimToUser(user,
                    new Claim(JwtClaimTypes.FamilyName, request.LastName));

                if (addClaimResult.IsError)
                {
                    _logger.LogError($"CreateAdminUserAsync, an error happened in AddOrUpdateClaimToUser : [{addClaimResult.ErrorMessage}]");
                    return ServiceResult<UserInfos>.Error(addClaimResult.ErrorMessage);
                }
            }

            if (string.IsNullOrEmpty(request.StoreId) == false)
            {
                var addClaimResult = await _userRepertory.AddOrUpdateClaimToUser(user,
                    new Claim(CustomJwtClaimTypes.StoreId, request.StoreId));

                if (addClaimResult.IsError)
                {
                    _logger.LogError($"CreateAdminUserAsync, an error happened in AddOrUpdateClaimToUser : [{addClaimResult.ErrorMessage}]");
                    return ServiceResult<UserInfos>.Error(addClaimResult.ErrorMessage);
                }
            }

            if (roleResult.IsError)
            {
                _logger.LogError(
                    $"CreateAdminUserAsync, an error happened in AddUserToRole : [{roleResult.ErrorMessage}]");
                return ServiceResult<UserInfos>.Error(roleResult.ErrorMessage);
            }

            var createdUser = await _userRepertory.GetUserByEmail(request.Email);

            if (createdUser.IsError)
            {
                _logger.LogError(
                    $"CreateAdminUserAsync, an error happened in GetUserByEmail : [{roleResult.ErrorMessage}]");
                return ServiceResult<UserInfos>.Error(createdUser.ErrorMessage);
            }

            return ServiceResult<UserInfos>.Ok(UserMapper.Map(createdUser.Entity));
        }


        public async Task<ServiceResultNoData> DisableUser(string userId)
        {
            var getUserResult = await _userRepertory.GetUserById(userId);

            if (getUserResult.IsError)
            {
                _logger.LogError(
                    $"DisableUser, an error happened in GetUserById : [{getUserResult.ErrorMessage}], for userId : [{userId}]");
                return ServiceResultNoData.Error(getUserResult.ErrorMessage);
            }

            if (getUserResult.IsNotFound)
            {
                _logger.LogWarning($"DisableUser, no user found for the user id : [{userId}]");
                return ServiceResultNoData.NotFound(getUserResult.ErrorMessage);
            }

            var lockOutResult = await _userRepertory.DisableUserAsync(getUserResult.Entity);

            if (lockOutResult.IsError)
            {
                _logger.LogError(
                    $"DisableUser, an error happened in DisableUserAsync : [{lockOutResult.ErrorMessage}]");
                return ServiceResultNoData.Error(lockOutResult.ErrorMessage);
            }

            var disableUserResult = await _userRepertory.SetUserAsDisabledAsync(getUserResult.Entity);

            if (disableUserResult.IsError)
            {
                _logger.LogError(
                    $"DisableUser, an error happened in SetUserAsDisabledAsync : [{disableUserResult.ErrorMessage}]");
                return ServiceResultNoData.Error(lockOutResult.ErrorMessage);
            }

            return ServiceResultNoData.Ok();
        }

        public async Task<ServiceResultNoData> EnableUser(string userId)
        {
            var getUserResult = await _userRepertory.GetUserById(userId);

            if (getUserResult.IsError)
            {
                _logger.LogError(
                    $"EnableUser, an error happened in GetUserById : [{getUserResult.ErrorMessage}], for userId : [{userId}]");
                return ServiceResultNoData.Error(getUserResult.ErrorMessage);
            }

            if (getUserResult.IsNotFound)
            {
                _logger.LogWarning($"EnableUser, no user found for the user id : [{userId}]");
                return ServiceResultNoData.NotFound(getUserResult.ErrorMessage);
            }

            var lockOutResult = await _userRepertory.EnableUserAsync(getUserResult.Entity);

            if (lockOutResult.IsError)
            {
                _logger.LogError($"EnableUser, an error happened in EnableUserAsync : [{lockOutResult.ErrorMessage}]");
                return ServiceResultNoData.Error(lockOutResult.ErrorMessage);
            }

            var enableUserResult = await _userRepertory.SetUserAsEnabledAsync(getUserResult.Entity);

            if (enableUserResult.IsError)
            {
                _logger.LogError(
                    $"EnableUser, an error happened in SetUserAsEnabledAsync : [{lockOutResult.ErrorMessage}]");
                return ServiceResultNoData.Error(lockOutResult.ErrorMessage);
            }

            return ServiceResultNoData.Ok();
        }

        public async Task<ServiceResultNoData> DisableStoreManager(string userId, string storeId)
        {
            var getUserResult = await _userRepertory.GetUserById(userId);

            if (getUserResult.IsError)
            {
                _logger.LogError(
                    $"DisableStoreManager, an error happened in GetUserById : [{getUserResult.ErrorMessage}], for userId : [{userId}]");
                return ServiceResultNoData.Error(getUserResult.ErrorMessage);
            }

            if (getUserResult.IsNotFound)
            {
                _logger.LogWarning($"DisableStoreManager, no user found for the user id : [{userId}]");
                return ServiceResultNoData.NotFound(getUserResult.ErrorMessage);
            }

            if (getUserResult.Entity.StoreId != storeId)
            {
                _logger.LogWarning($"DisableStoreManager, the user store id is not matching : [{storeId}]");
                return ServiceResultNoData.Conflict($"the user store id is not matching : [{storeId}]");
            }

            var lockOutResult = await _userRepertory.DisableUserAsync(getUserResult.Entity);

            if (lockOutResult.IsError)
            {
                _logger.LogError($"DisableStoreManager, an error happened in DisableUserAsync : [{lockOutResult.ErrorMessage}]");
                return ServiceResultNoData.Error(lockOutResult.ErrorMessage);
            }

            var disableUserResult = await _userRepertory.SetUserAsDisabledAsync(getUserResult.Entity);

            if (disableUserResult.IsError)
            {
                _logger.LogError(
                    $"DisableUser, an error happened in SetUserAsDisabledAsync : [{disableUserResult.ErrorMessage}]");
                return ServiceResultNoData.Error(lockOutResult.ErrorMessage);
            }

            return ServiceResultNoData.Ok();
        }

        public async Task<ServiceResultNoData> EnableStoreManager(string userId, string storeId)
        {
            var getUserResult = await _userRepertory.GetUserById(userId);

            if (getUserResult.IsError)
            {
                _logger.LogError(
                    $"EnableUser, an error happened in GetUserById : [{getUserResult.ErrorMessage}], for userId : [{userId}]");
                return ServiceResultNoData.Error(getUserResult.ErrorMessage);
            }

            if (getUserResult.IsNotFound)
            {
                _logger.LogWarning($"EnableUser, no user found for the user id : [{userId}]");
                return ServiceResultNoData.NotFound(getUserResult.ErrorMessage);
            }

            var lockOutResult = await _userRepertory.EnableUserAsync(getUserResult.Entity);

            if (lockOutResult.IsError)
            {
                _logger.LogError($"EnableUser, an error happened in EnableUserAsync : [{lockOutResult.ErrorMessage}]");
                return ServiceResultNoData.Error(lockOutResult.ErrorMessage);
            }

            var enableUserResult = await _userRepertory.SetUserAsEnabledAsync(getUserResult.Entity);

            if (enableUserResult.IsError)
            {
                _logger.LogError(
                    $"EnableUser, an error happened in SetUserAsEnabledAsync : [{lockOutResult.ErrorMessage}]");
                return ServiceResultNoData.Error(lockOutResult.ErrorMessage);
            }

            return ServiceResultNoData.Ok();
        }

        public async Task<ServiceResultNoData> AddToRoles(string userId, IReadOnlyList<string> rolesToAddTo)
        {
            var getUserResult = await GetUserById(userId);

            if (getUserResult.IsNotFound)
            {
                _logger.LogWarning($"AddToRoles, a not found happened in GetUserById for userId : [{userId}]");
                return ServiceResultNoData.NotFound();
            }

            if (getUserResult.IsError)
            {
                _logger.LogError(
                    $"AddToRoles,  an error happened in GetUserById : [{getUserResult.ErrorMessage}], for userId : [{userId}]");
                return ServiceResultNoData.Error(getUserResult.ErrorMessage);
            }

            var getUserRolesResult = await _userRepertory.GetUserRoles(getUserResult.Data);

            if (getUserRolesResult.IsError)
            {
                _logger.LogError(
                    $"AddToRoles, an error happened in GetUserRoles : [{getUserRolesResult.ErrorMessage}]");
                return ServiceResultNoData.Error(getUserRolesResult.ErrorMessage);
            }

            var rolesToAdd = rolesToAddTo.Where(rta =>
                getUserRolesResult.Entity.Any(ur => ur.Contains(rta) == false)).ToList();

            if (rolesToAdd.Any() == false)
                return ServiceResultNoData.Ok();

            var changeRoleResult = await _userRepertory.AddUserToRoles(getUserResult.Data, rolesToAdd);

            if (changeRoleResult.IsError)
            {
                _logger.LogError(
                    $"AddToRoles, an error happened in AddUserToRoles : [{changeRoleResult.ErrorMessage}]");
                return ServiceResultNoData.Error(changeRoleResult.ErrorMessage);
            }

            return ServiceResultNoData.Ok();
        }

        public async Task<ServiceResultNoData> RemoveFromRoles(string userId, IReadOnlyList<string> rolesToRemoveFrom)
        {
            var getUserResult = await GetUserById(userId);

            if (getUserResult.IsNotFound)
            {
                _logger.LogWarning($"RemoveFromRoles, a not found happened in GetUserById for userId : [{userId}]");
                return ServiceResultNoData.NotFound();
            }
            else if (getUserResult.IsError)
            {
                _logger.LogError(
                    $"RemoveFromRoles, an error happened in GetUserById : [{getUserResult.ErrorMessage}], for userId : [{userId}]");
                return ServiceResultNoData.Error(getUserResult.ErrorMessage);
            }

            var getUserRolesResult = await _userRepertory.GetUserRoles(getUserResult.Data);

            if (getUserRolesResult.IsError)
            {
                _logger.LogError(
                    $"RemoveFromRoles, an error happened in GetUserRoles : [{getUserRolesResult.ErrorMessage}]");
                return ServiceResultNoData.Error(getUserRolesResult.ErrorMessage);
            }

            var rolesToRemove = rolesToRemoveFrom.Where(rtr =>
                getUserRolesResult.Entity.Any(ur => ur.Contains(rtr))).ToList();

            if (rolesToRemove.Any() == false)
                return ServiceResultNoData.Ok();

            if (getUserRolesResult.Entity.Count == 1
                || getUserRolesResult.Entity
                    .All(ur => rolesToRemove.Any(rr => rr == ur)))
            {
                _logger.LogWarning(
                    $"RemoveFromRoles, tried to remove role for user : [{userId}], but this user only have 1 role and a user cannot be role less");
                return ServiceResultNoData.Conflict(getUserRolesResult.ErrorMessage);
            }

            var changeRoleResult = await _userRepertory.RemoveUserFromRoles(getUserResult.Data, rolesToRemove);

            if (changeRoleResult.IsError)
            {
                _logger.LogError(
                    $"RemoveFromRoles, an error happened in RemoveUserFromRoles : [{getUserRolesResult.ErrorMessage}]");
                return ServiceResultNoData.Error(changeRoleResult.ErrorMessage);
            }

            return ServiceResultNoData.Ok();
        }

        public async Task<ServiceResult<UpdateUserEmailResponse>> UpdateUserEmailAndGetCode(string userId,
            string newDesiredEmail)
        {
            var checkIfEmailIsAvailable = await GetUserByEmail(newDesiredEmail);

            if (checkIfEmailIsAvailable.IsOk)
            {
                _logger.LogWarning($"GetUserByEmail, an conflict happened with email [{newDesiredEmail}]");
                return ServiceResult<UpdateUserEmailResponse>.Conflict(
                    $"the email [{newDesiredEmail}] is already in use");
            }
            else if (checkIfEmailIsAvailable.IsError)
            {
                _logger.LogError($"GetUserByEmail, an error happened with email [{newDesiredEmail}] : error message = [{checkIfEmailIsAvailable.ErrorMessage}]");
                return ServiceResult<UpdateUserEmailResponse>.Error(checkIfEmailIsAvailable.ErrorMessage);
            }

            var changeUserEmailResult = await ChangeUserEmail(userId, newDesiredEmail);

            if (changeUserEmailResult.IsNotFound)
            {
                _logger.LogWarning($"ChangeUserEmail, the user with id : [{userId}] could not be found");
                return ServiceResult<UpdateUserEmailResponse>.NotFound(changeUserEmailResult.ErrorMessage);
            }
            else if (changeUserEmailResult.IsError)
            {
                _logger.LogError(
                    $"ChangeUserEmail, an error happened with id : [{userId}] : error message = [{changeUserEmailResult.ErrorMessage}]");
                return ServiceResult<UpdateUserEmailResponse>.Error(changeUserEmailResult.ErrorMessage);
            }
            else
            {
                var getUserResult = await GetUserById(userId);

                if (getUserResult.IsError)
                {
                    _logger.LogError(
                        $"GetUserById, an error happened with userId [{userId}] : error message = [{getUserResult.ErrorMessage}]");
                    return ServiceResult<UpdateUserEmailResponse>.Error(getUserResult.ErrorMessage);
                }
                else if (getUserResult.IsNotFound)
                {
                    _logger.LogWarning(
                        $"GetUserById, the user with id : [{userId}] could not be found : error message = [{getUserResult.ErrorMessage}]");
                    return ServiceResult<UpdateUserEmailResponse>.NotFound(getUserResult.ErrorMessage);
                }
                else
                {
                    var getEmailVerifTokenResult = await GetEmailVerificationToken(getUserResult.Data);

                    if (getEmailVerifTokenResult.IsError)
                    {
                        _logger.LogError(
                            $"GetEmailVerificationToken, an error happened with userId [{userId}] : error message = [{getEmailVerifTokenResult.ErrorMessage}]");
                        return ServiceResult<UpdateUserEmailResponse>.Error(getEmailVerifTokenResult.ErrorMessage);
                    }
                    else if (getEmailVerifTokenResult.IsNotFound)
                    {
                        _logger.LogWarning(
                            $"GetEmailVerificationToken, the user with id : [{userId}] could not be found : error message = [{getEmailVerifTokenResult.ErrorMessage}]");
                        return ServiceResult<UpdateUserEmailResponse>.NotFound(getEmailVerifTokenResult.ErrorMessage);
                    }
                    else
                        return ServiceResult<UpdateUserEmailResponse>.Ok(
                            UpdateUserEmailResponse.GetObject(getUserResult.Data.UserName,
                                getEmailVerifTokenResult.Data));
                }
            }
        }

        public async Task<ServiceResult<GetUserConfirmationEmailTokenResponse>> GetUserConfirmationEmailToken(string userId)
        {
            var getUserResult = await GetUserById(userId);

            if (getUserResult.IsNotFound)
            {
                _logger.LogWarning($"GetUserById, a not found happened for the userId : [{userId}]");
                return ServiceResult<GetUserConfirmationEmailTokenResponse>.NotFound($"The user with id : {userId} does not exist");
            }
            else if (getUserResult.IsError)
            {
                _logger.LogError($"GetUserById, an error happened for the userId : [{userId}] : error message = [{getUserResult.ErrorMessage}]");
                return ServiceResult<GetUserConfirmationEmailTokenResponse>.Error(getUserResult.ErrorMessage);
            }

            var getEmailVerifTokenResult = await GetEmailVerificationToken(getUserResult.Data);

            if (getEmailVerifTokenResult.IsError)
            {
                _logger.LogError($"GetEmailVerificationToken, an error happened for the userId : [{userId}] : error message = [{getEmailVerifTokenResult.ErrorMessage}]");
                return ServiceResult<GetUserConfirmationEmailTokenResponse>.Error(getEmailVerifTokenResult.ErrorMessage);
            }

            return ServiceResult<GetUserConfirmationEmailTokenResponse>.Ok(
                GetUserConfirmationEmailTokenResponse.GetObject(getUserResult.Data.UserName,
                    getEmailVerifTokenResult.Data));
        }

        public async Task<ServiceResult<GetUserResetPasswordTokenResponse>> GetUserResetPasswordToken(string userId)
        {
            var getUserResult = await GetUserById(userId);

            if (getUserResult.IsNotFound)
            {
                _logger.LogWarning($"GetUserById, a not found happened for the userId : [{userId}]");
                return ServiceResult<GetUserResetPasswordTokenResponse>.NotFound($"The user with id : {userId} does not exist");
            }
            else if (getUserResult.IsError)
            {
                _logger.LogError($"GetUserById, an error happened for the userId : [{userId}] : error message = [{getUserResult.ErrorMessage}]");
                return ServiceResult<GetUserResetPasswordTokenResponse>.Error(getUserResult.ErrorMessage);
            }

            var getResetPasswordTokenResult = await GetResetPasswordCode(getUserResult.Data);

            if (getResetPasswordTokenResult.IsError)
            {
                _logger.LogError($"GetResetPasswordCode, an error happened for the userId : [{userId}] : error message = [{getResetPasswordTokenResult.ErrorMessage}]");
                return ServiceResult<GetUserResetPasswordTokenResponse>.Error(getResetPasswordTokenResult.ErrorMessage);
            }

            return ServiceResult<GetUserResetPasswordTokenResponse>.Ok(
                GetUserResetPasswordTokenResponse.GetObject(getUserResult.Data.UserName,
                    getResetPasswordTokenResult.Data));
        }

        public async Task<ServiceResult<IReadOnlyList<UserNameAndIdResponse>>> GetUsersForUserIdList(List<string> userIds, CancellationToken ct)
        {
            if (userIds == null || userIds.Count == 0)
            {
                _logger.LogWarning("GetUsersForUserIdList tried to start with an empty or null list");
                return ServiceResult<IReadOnlyList<UserNameAndIdResponse>>.Conflict("GetUsersForUserIdList tried to start with an empty or null list");
            }

            var userForListResult = await _userRepertory.GetUsersForUserIdList(userIds, ct);

            if (userForListResult.IsError)
            {
                _logger.LogError(
                    $"GetUsersForUserIdList, an error happened error message = [{userForListResult.ErrorMessage}]");
                return ServiceResult<IReadOnlyList<UserNameAndIdResponse>>.Error(userForListResult.ErrorMessage);
            }
            else if (userForListResult.IsNotFound)
            {
                _logger.LogWarning($"GetUsersForUserIdList, a not found happened with message : [{userForListResult.ErrorMessage}]");
                return ServiceResult<IReadOnlyList<UserNameAndIdResponse>>.NotFound($"GetUsersForUserIdList, a not found happened with message : [{userForListResult.ErrorMessage}]");
            }

            return ServiceResult<IReadOnlyList<UserNameAndIdResponse>>.Ok(userForListResult.Entity.Select(UserMapper.MapLookUp).ToList());
        }

        public async Task<ServiceResult<IReadOnlyList<UserUrlProfileResponse>>> GetUsersProfileForUserEmailList(List<string> emailList, CancellationToken ct)
        {
            if (emailList == null || emailList.Count == 0)
            {
                _logger.LogWarning("GetUsersForUserIdList tried to start with an empty or null list");
                return ServiceResult<IReadOnlyList<UserUrlProfileResponse>>.Conflict("GetUsersProfileForUserEmailList tried to start with an empty or null list");
            }

            var userForListResult = await _userRepertory.GetUsersUrlProfileForUserEmailList(emailList, ct);

            if (userForListResult.IsError)
            {
                _logger.LogError(
                    $"GetUsersProfileForUserEmailList, an error happened error message = [{userForListResult.ErrorMessage}]");
                return ServiceResult<IReadOnlyList<UserUrlProfileResponse>>.Error(userForListResult.ErrorMessage);
            }
            else if (userForListResult.IsNotFound)
            {
                _logger.LogWarning($"GetUsersForUserIdList, a not found happened with message : [{userForListResult.ErrorMessage}]");
                return ServiceResult<IReadOnlyList<UserUrlProfileResponse>>.NotFound($"GetUsersProfileForUserEmailList, a not found happened with message : [{userForListResult.ErrorMessage}]");
            }

            return ServiceResult<IReadOnlyList<UserUrlProfileResponse>>.Ok(userForListResult.Entity.Select(UserMapper.MapUrlProfile).ToList());
        }


        public async Task<ServiceResult<string>> GetUserUrlProfile(string userId, CancellationToken ct)
        {

            var userUrlResult = await _userRepertory.GetUserUrlProfile(userId, ct);

            if (userUrlResult.IsError)
            {
                _logger.LogError(
                    $"GetUsersForUserIdList, an error happened error message = [{userUrlResult.ErrorMessage}]");
                return ServiceResult<string>.Error(userUrlResult.ErrorMessage);
            }
            else if (userUrlResult.IsNotFound)
            {
                _logger.LogWarning($"GetUserUrlProfile, a not found happened with message : [{userUrlResult.ErrorMessage}]");
                return ServiceResult<string>.NotFound($"[{userUrlResult.ErrorMessage}]");
            }

            return ServiceResult<string>.Ok(userUrlResult.Entity);
        }

    }
}
