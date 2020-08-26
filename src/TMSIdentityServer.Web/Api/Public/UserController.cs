using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.Services.UserService;
using TMSIdentityServer.Shared.Models.WebApi.RequestObject;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Web.Api.Public
{
    [Route("api/v{version:apiVersion}/User")]
    public class UserController : UserApiControllerBase
    {
        private readonly ILogger<UserController> _logger;
        private readonly IUserService _userService;

        public UserController(ILogger<UserController> logger,
            IUserService userService)
        {
            _logger = logger;
            _userService = userService;
        }

        /// <summary>
        /// Send a password reset email using the bearer user id
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Reset")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ResetPasswordAsync()
        {
            _logger.LogInformation($"[Users] trying to reset the user password for user : [{UserId}]");

            var getUserResetPasswordResult = await _userService.GetUserResetPasswordToken(UserId);

            if (getUserResetPasswordResult.IsNotFound )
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
                    GetCallBackUrl("ResetPassword", "Account", new { userId = UserId, code = getUserResetPasswordResult.Data.Code }));

                if (sendEmailResult.IsError)
                {
                    throw new ApplicationException(sendEmailResult.ErrorMessage);
                }
                else
                    return NoContent();
            }
        }

        //todo do something for this
        /// <summary>
        /// Get list of user email but user Id (for ticketing api only)
        /// </summary>
        /// <param name="getUserList"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("EmailList")]
        [ProducesResponseType(typeof(EmailQueryResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> GetEmailListByUserIdListAsync([FromBody] GetUserEmailListRequest getUserList)
        {
            _logger.LogInformation("[Users] Ticketing api getting list of users");

            if (getUserList?.UserIds == null || getUserList.UserIds.Count < 1)
            {
                _logger.LogWarning("GetEmailListByUserIdListAsync, the list userId was null or empty");
                return UnprocessableEntity(new ApiCallErrorResponse(StatusCodes.Status422UnprocessableEntity, "Cannot send an empty list"));
            }

            var getUserListResult = await _userService.GetUserEmailListByUserIds(getUserList);

            if (getUserListResult.IsError)
            {
                throw new ApplicationException(getUserListResult.ErrorMessage);
            }
            else
                return Ok(getUserListResult.Data);
        }

        /// <summary>
        /// Send confirmation email to user using the userId contained in the bearer token
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Confirm")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SendConfirmUserEmailAsync()
        {
            _logger.LogInformation($"[Users] asked to send a new confirmation email for user : [{UserId}]");

            var getUserConfirmationTokenResult = await _userService.GetUserConfirmationEmailToken(UserId);

            if (getUserConfirmationTokenResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, getUserConfirmationTokenResult.ErrorMessage));
            }
            else if (getUserConfirmationTokenResult.IsError)
            {
                throw new ApplicationException(getUserConfirmationTokenResult.ErrorMessage);
            }
            else
            {
                var sendEmailResult = await _userService.SendConfirmationEmail(getUserConfirmationTokenResult.Data.UserName, GetCallBackUrl("ConfirmEmail", "Account", new { userId = UserId, token = getUserConfirmationTokenResult.Data.Code }));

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
        /// Changer User Email / login name
        /// </summary>
        /// <param name="userInfo"></param>
        /// <returns></returns>
        [HttpPatch]
        [Route("ChangeEmail")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> ChangeUserEmail([FromBody] ChangeUserEmailRequest userInfo)//todo test this
        {
            _logger.LogInformation($"[Users] trying to change the user email for user : [{UserId}]");

            var changeEmailResult = await _userService.UpdateUserEmailAndGetCode(UserId, userInfo.NewEmail);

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
                var sendEmailResult = await _userService.SendConfirmationEmail(changeEmailResult.Data.UserName, GetCallBackUrl("ConfirmEmail", "Account", new { userId = UserId, token = changeEmailResult.Data.Code }));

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
        /// Update User info
        /// </summary>
        /// <param name="userInfoRequest"></param>
        /// <returns></returns>
        [HttpPatch]
        [Route("UpdateUser")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> ChangeUserDetails([FromBody] UpdateUserInfosRequest userInfoRequest)
        {
            _logger.LogInformation($"[Users] trying to change user info for user : [{UserId}]");

            if (userInfoRequest.HasAllPropertiesEmpty())
            {
                _logger.LogWarning($"UpdateUserInfosRequest, no new values been passed to update the user with id : [{UserId}]");
                return UnprocessableEntity(new ApiCallErrorResponse(StatusCodes.Status422UnprocessableEntity, "少なくとも1つの項目を変更して、再試行してください。"));
            }

            var updateUserResult = await _userService.ChangeUserInfos(UserId, userInfoRequest);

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
                return Conflict(new ApiCallErrorResponse(StatusCodes.Status404NotFound, updateUserResult.ErrorMessage));
            }
            else
                return NoContent();
        }

        /// <summary>
        /// Get userName and Url Profile by user Id list
        /// </summary>
        /// <param name="userIds"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UserNames")]
        [ProducesResponseType(typeof(List<UserNameAndIdResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> GetUsersForUserIdListAsync([FromBody][Required][NotNull] List<string> userIds,
            CancellationToken ct)
        {
            _logger.LogInformation("[Users] getting list of users by user id list");

            if (userIds == null || userIds.Count < 1)
            {
                _logger.LogWarning("GetUsersForUserIdListAsync, the list userId was null or empty");
                return UnprocessableEntity(new ApiCallErrorResponse(StatusCodes.Status422UnprocessableEntity, "Cannot send an empty list"));
            }

            var getUserListResult = await _userService.GetUsersForUserIdList(userIds, ct);

            if (getUserListResult.IsError)
            {
                throw new ApplicationException(getUserListResult.ErrorMessage);
            }
            else if (getUserListResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, "No Users Found for the provided list of ids"));
            }
            else
                return Ok(getUserListResult.Data);
        }


        /// <summary>
        /// Set PokePayUserId only once
        /// </summary>
        /// <param name="pokePayUserId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SetPokePayUserId")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> SetPokePayUserIdAsync([Required][NotNull] string pokePayUserId, 
            CancellationToken ct)
        {
            _logger.LogInformation("[Users] Setting PokePayUserIdc");

            if (pokePayUserId == null)
            {
                _logger.LogWarning("SetPokePayUserIdAsync, pokePayUserId was null");
                return UnprocessableEntity(new ApiCallErrorResponse(StatusCodes.Status422UnprocessableEntity, "Cannot send empty parameters"));
            }
            if (UserId == null)
            {
                _logger.LogWarning("SetPokePayUserIdAsync, UserId == null");
                return UnprocessableEntity(new ApiCallErrorResponse(StatusCodes.Status422UnprocessableEntity, "User not found"));
            }

            var getUserResult = await _userService.SetPokePayUserId(UserId, pokePayUserId, ct);

            if (getUserResult.IsError)
            {
                throw new ApplicationException(getUserResult.ErrorMessage);
            }
            else if (getUserResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, "No User Found for the provided id"));
            }
            else
                return Ok();
        }

        /// <summary>
        /// Patch PokePayUserId
        /// </summary>
        /// <param name="pokePayUserId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpPatch]
        [Route("UpdatePokePayUserId")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> UpdatePokePayUserIdAsync([Required][NotNull] string pokePayUserId,
            CancellationToken ct)
        {
            _logger.LogInformation("[Users] UpdatePokePayUserIdAsync");

            if (pokePayUserId == null)
            {
                _logger.LogWarning("UpdatePokePayUserIdAsync, pokePayUserId was null");
                return UnprocessableEntity(new ApiCallErrorResponse(StatusCodes.Status422UnprocessableEntity, "Cannot send empty parameters"));
            }
            if (UserId == null)
            {
                _logger.LogWarning("UpdatePokePayUserIdAsync, UserId == null");
                return UnprocessableEntity(new ApiCallErrorResponse(StatusCodes.Status422UnprocessableEntity, "User not found"));
            }

            var getUserResult = await _userService.SetPokePayUserId(UserId, pokePayUserId, ct , true);

            if (getUserResult.IsError)
            {
                throw new ApplicationException(getUserResult.ErrorMessage);
            }
            else if (getUserResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, "No User Found for the provided id"));
            }
            else
                return Ok();
        }

        /// <summary>
        /// Get PokePayUserId By email address
        /// </summary>
        /// <param name="email"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetPokePayUserIdByEmail")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> GetPokePayUserIdByEmailAsync([Required][NotNull] string email, CancellationToken ct)
        {
            _logger.LogInformation("[Users] Setting PokePayUserIdc");

            if (email == null)
            {
                _logger.LogWarning("SetPokePayUserIdAsync, userId or pokePayUserId was null");
                return UnprocessableEntity(new ApiCallErrorResponse(StatusCodes.Status422UnprocessableEntity, "Cannot send empty parameters"));
            }

            var getUserResult = await _userService.GetPokePayUserIdByEmail(email, ct);

            if (getUserResult.IsError)
            {
                throw new ApplicationException(getUserResult.ErrorMessage);
            }
            else if (getUserResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, "No PokePay Id Found for the provided email"));
            }
            else
                return Ok(getUserResult.Data);
        }

        /// <summary>
        /// Get PokePayUserId by token
        /// </summary>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetPokePayUserId")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> GetPokePayUserIdAsync(CancellationToken ct)
        {
            _logger.LogInformation("[Users] Setting PokePayUserIdc");

            if (UserId == null)
            {
                _logger.LogWarning("GetPokePayUserIdAsync, userId  was null");
                return UnprocessableEntity(new ApiCallErrorResponse(StatusCodes.Status422UnprocessableEntity, "Cannot send empty parameters"));
            }

            var getUserResult = await _userService.GetPokePayUserId(UserId, ct);

            if (getUserResult.IsError)
            {
                throw new ApplicationException(getUserResult.ErrorMessage);
            }
            else if (getUserResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, "No PokePay Id Found for the provided email"));
            }
            else
                return Ok(getUserResult.Data);
        }

        /// <summary>
        /// Get  Url Profile List by Email List
        /// </summary>
        /// <param name="userEmails"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UserProfileList")]
        [ProducesResponseType(typeof(List<UserUrlProfileResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> GetUsersUrlProfileForEmailListAsync([FromBody][Required][NotNull] List<string> userEmails,
            CancellationToken ct)
        {
            _logger.LogInformation("[Users] getting list of users Url Profile by user email  list");

            if (userEmails == null || userEmails.Count < 1)
            {
                _logger.LogWarning("GetUsersForUserIdListAsync, the list userId was null or empty");
                return UnprocessableEntity(new ApiCallErrorResponse(StatusCodes.Status422UnprocessableEntity, "Cannot send an empty list"));
            }

            var getUserListResult = await _userService.GetUsersProfileForUserEmailList(userEmails, ct);

            if (getUserListResult.IsError)
            {
                throw new ApplicationException(getUserListResult.ErrorMessage);
            }
            else if (getUserListResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, "No Users Found for the provided list of ids"));
            }
            else
                return Ok(getUserListResult.Data);
        }


        /// <summary>
        /// Get url picture profile from user token
        /// </summary>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("UserProfile")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> GetUserUrlProfileAsync( CancellationToken ct)
        {
            _logger.LogInformation("[GetUserUrlProfileAsync] getting url of user by user id");

            if (UserId == null)
            {
                _logger.LogWarning("GetUserUrlProfileAsync, userId was null or empty");
                return UnprocessableEntity(new ApiCallErrorResponse(StatusCodes.Status422UnprocessableEntity, "UserId is null"));
            }

            var getUserUrlResult = await _userService.GetUserUrlProfile(UserId, ct);

            if (getUserUrlResult.IsError)
            {
                throw new ApplicationException(getUserUrlResult.ErrorMessage);
            }
            else if (getUserUrlResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, $"{getUserUrlResult.ErrorMessage}"));
            }
            else
                return Ok(getUserUrlResult.Data);
        }

#if DEBUG
        /// <summary>
        /// test if you can brew coffee with a tea pot
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("coffee")]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status418ImATeapot)]
        public IActionResult BrewCoffee()
        {
            return StatusCode(StatusCodes.Status418ImATeapot, new ApiCallErrorResponse(StatusCodes.Status418ImATeapot, "The server refuses the attempt to brew coffee with a teapot."));
        }
#endif
    }
}