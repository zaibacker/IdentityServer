using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.Services.UserService;
using TMSIdentityServer.Shared.Models.WebApi.RequestObject;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Web.Api.Admin
{
    [Route("api/v{version:apiVersion}/Admin/Update")]
    public class UserUpdateController : AdminApiControllerBase
    {
        private readonly ILogger<UserUpdateController> _logger;
        private readonly IUserService _userService;

        public UserUpdateController(ILogger<UserUpdateController> logger,
            IUserService userService)
        {
            _logger = logger;
            _userService = userService;
        }

        /// <summary>
        /// Remove all user info in Db except userId
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("DeleteSoft/{userId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiCallErrorResponse),StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CleanUserInfos([FromRoute] string userId)
        {
            _logger.LogInformation($"[Admin] CleanUserInfos started for User [{userId}]");

            if (string.IsNullOrEmpty(userId))
            {
                _logger.LogWarning($"CleanUserInfos, the user id passed was null or empty : [{userId}]");
                return UnprocessableEntity("No user found with this logon Name");
            }
            
            var softDeleteResult = await _userService.SoftDeleteUser(userId);

            if (softDeleteResult.IsError)
            {
                throw new ApplicationException(softDeleteResult.ErrorMessage);
            }
            else if (softDeleteResult.IsNotFound)
            {
                _logger.LogWarning($"CleanUserInfos, no user found for the user id : [{userId}]");
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, softDeleteResult.ErrorMessage));
            }
            else
                return NoContent();
        }

        /// <summary>
        /// Disable a user
        /// </summary>
        /// <param name="userId">User to disable</param>
        /// <returns></returns>
        [HttpPatch]
        [Route("DisableUser/{userId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AdminDisableUser([FromRoute] string userId)
        {
            _logger.LogInformation($"[Admin] AdminDisableUser started for User [{userId}]");

            var disableResult = await _userService.DisableUser(userId);

            if (disableResult.IsError)
            {
                throw new ApplicationException(disableResult.ErrorMessage);
            }
            else if (disableResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, disableResult.ErrorMessage));
            }
            else
                return NoContent();
        }

        /// <summary>
        /// Enable a user
        /// </summary>
        /// <param name="userId">User to Enable/Re-enable</param>
        /// <returns></returns>
        [HttpPatch]
        [Route("EnableUser/{userId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AdminEnableUser([FromRoute] string userId)
        {
            _logger.LogInformation($"[Admin] AdminEnableUser started for User [{userId}]");

            var enableResult = await _userService.EnableUser(userId);

            if (enableResult.IsError)
            {
                throw new ApplicationException(enableResult.ErrorMessage);
            }
            else if (enableResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, enableResult.ErrorMessage));
            }
            else
                return NoContent();
        }

        /// <summary>
        /// add user to roles
        /// </summary>
        /// <param name="userId">User to change the roles</param>
        /// <param name="roleToAddToRequest">Roles to add the user to</param>
        /// <returns></returns>
        [HttpPatch]
        [Route("Roles/{userId}/Add")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AdminAddUserToRoles([FromRoute] string userId,
            [FromBody] AddUserToRolesRequest roleToAddToRequest)
        {
            _logger.LogInformation($"[Admin] AdminAddUserToRoles started for User [{userId}]");

            var addUserToRolesResult = await _userService.AddToRoles(userId, roleToAddToRequest.RolesToAddTo);

            if (addUserToRolesResult.IsError)
            {
                throw new ApplicationException(addUserToRolesResult.ErrorMessage);
            }
            else if (addUserToRolesResult.IsNotFound)
            {
                _logger.LogWarning($"AdminAddUserToRoles, no user found for the user id : [{userId}]");
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, addUserToRolesResult.ErrorMessage));
            }
            else
                return NoContent();
        }

        /// <summary>
        /// remove user from roles
        /// </summary>
        /// <param name="userId">User to change the roles</param>
        /// <param name="rolesToRemoveUserFrom">Roles to remove the user from</param>
        /// <returns></returns>
        [HttpPatch]
        [Route("Roles/{userId}/Remove")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> AdminRemoveUserFromRoles([FromRoute] string userId,
            [FromBody] RemoveUserFromRolesRequest rolesToRemoveUserFrom)
        {
            _logger.LogInformation($"[Admin] AdminRemoveUserFromRoles started for User [{userId}]");

            var removeUserFromRolesResult = await _userService.RemoveFromRoles(userId, rolesToRemoveUserFrom.RolesToRemoveFrom);
            
            if (removeUserFromRolesResult.IsError)
            {
                throw new ApplicationException(removeUserFromRolesResult.ErrorMessage);
            }
            else if (removeUserFromRolesResult.IsNotFound)
            {
                _logger.LogWarning($"AdminRemoveUserFromRoles, no user found for the user id : [{userId}]");
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, removeUserFromRolesResult.ErrorMessage));
            }
            else if (removeUserFromRolesResult.IsConflict)
            {
                return Conflict(new ApiCallErrorResponse(StatusCodes.Status409Conflict, removeUserFromRolesResult.ErrorMessage));
            }
            else
                return NoContent();
        }

        /// <summary>
        /// Update User info from Admin Portal
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="userInfoRequest"></param>
        /// <returns></returns>
        [HttpPatch]
        [Route("{userId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> AdminChangeUserDetails([FromRoute]string userId,
            [FromBody] AdminUpdateUserInfosRequest userInfoRequest)
        {
            _logger.LogInformation($"[Users] trying to change user info for user : [{userId}]");

            if (userInfoRequest.HasAllPropertiesEmpty())
            {
                _logger.LogWarning($"UpdateUserInfosRequest, no new values been passed to update the user with id : [{userId}]");
                return UnprocessableEntity(new ApiCallErrorResponse(StatusCodes.Status422UnprocessableEntity, "少なくとも1つの項目を変更して、再試行してください。"));
            }

            var updateUserResult = await _userService.ChangeUserInfosForAdmin(userId, userInfoRequest);

            if (updateUserResult.IsError)
            {
                throw new ApplicationException(updateUserResult.ErrorMessage);
            }
            else if (updateUserResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, updateUserResult.ErrorMessage));
            }
            else if (updateUserResult.IsConflict)
            {
                return Conflict(new ApiCallErrorResponse(StatusCodes.Status409Conflict, updateUserResult.ErrorMessage));
            }
            else
                return NoContent();
        }

        /// <summary>
        /// Changer User Email / login name
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="userInfo"></param>
        /// <returns></returns>
        [HttpPatch]
        [Route("Email/{userId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> AdminChangeUserEmail([FromRoute] string userId, [FromBody] ChangeUserEmailRequest userInfo)//todo test this
        {
            _logger.LogInformation($"[Users] trying to change the user email for user : [{userId}]");

            var changeEmailResult = await _userService.UpdateUserEmailAndGetCode(userId, userInfo.NewEmail);

            if (changeEmailResult.IsConflict)
            {
                return Conflict(new ApiCallErrorResponse(StatusCodes.Status409Conflict, $"the email [{userInfo.NewEmail}] is already in use"));
            }
            else if (changeEmailResult.IsError)
            {
                throw new ApplicationException(changeEmailResult.ErrorMessage);
            }
            else if (changeEmailResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, changeEmailResult.ErrorMessage));
            }
            else
            {
                var sendEmailResult = await _userService.SendConfirmationEmail(changeEmailResult.Data.UserName, GetCallBackUrl("ConfirmEmail", "Account", new { userId, token = changeEmailResult.Data.Code }));

                if (sendEmailResult.IsError)
                {
                    throw new ApplicationException(sendEmailResult.ErrorMessage);
                }
                else if (sendEmailResult.IsNotFound)
                {
                    return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, sendEmailResult.ErrorMessage));
                }
                else
                    return NoContent();
            }
        }

        /// <summary>
        /// Send a password reset email using the bearer user id
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Password/{userId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AdminResetPasswordAsync([FromRoute] string userId)
        {
            _logger.LogInformation($"[Users] trying to reset the user password for user : [{userId}]");

            var getUserResetPasswordResult = await _userService.GetUserResetPasswordToken(userId);

            if (getUserResetPasswordResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, getUserResetPasswordResult.ErrorMessage));
            }
            else if (getUserResetPasswordResult.IsError)
            {
                throw new ApplicationException(getUserResetPasswordResult.ErrorMessage);
            }
            else
            {
                var sendEmailResult = await _userService.SendResetPasswordEmail(getUserResetPasswordResult.Data.UserName,
                    GetCallBackUrl("ResetPassword", "Account", new { userId, code = getUserResetPasswordResult.Data.Code }));

                if (sendEmailResult.IsError)
                {
                    throw new ApplicationException(sendEmailResult.ErrorMessage);
                }
                else
                    return NoContent();
            }
        }

        /// <summary>
        /// Reset pokepay user id using the bearer user id
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ResetPokePayId/{userId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AdminResetPokePayIdAsync([FromRoute] string userId, CancellationToken ct)
        {
            _logger.LogInformation($"[Users] trying to reset the user pokepay user id for user : [{userId}]");

            var getUserResetPokepayIdResult = await _userService.ResetPokepayId(userId,ct);

            if (getUserResetPokepayIdResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, getUserResetPokepayIdResult.ErrorMessage));
            }
            else if (getUserResetPokepayIdResult.IsError)
            {
                throw new ApplicationException(getUserResetPokepayIdResult.ErrorMessage);
            }
             else
                 return NoContent();
        }

    }
}