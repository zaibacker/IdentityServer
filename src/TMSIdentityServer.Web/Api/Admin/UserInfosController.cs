using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.Services.UserService;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Web.Api.Admin
{
    [Route("api/v{version:apiVersion}/Admin/User")]
    public class UserInfosController : AdminApiControllerBase
    {
        private readonly ILogger<UserInfosController> _logger;
        private readonly IUserService _userService;

        public UserInfosController(ILogger<UserInfosController> logger,
            IUserService userService)
        {
            _logger = logger;
            _userService = userService;
        }

        /// <summary>
        /// Get user info by userId
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("{userId}")]
        [ProducesResponseType(typeof(UserInfos), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> GetUserInfosAsync([FromRoute] string userId)
        {
            _logger.LogInformation($"[Admin] GetUserInfosAsync started for user [{userId}]");

            if (string.IsNullOrEmpty(userId))
            {
                _logger.LogWarning("GetUserInfosAsync, called with a null or empty userId parameter");
                return UnprocessableEntity(new ApiCallErrorResponse(StatusCodes.Status422UnprocessableEntity, "GetUserInfosAsync, called with a null or empty userId parameter"));
            }

            var getUserInfoResult = await _userService.GetUserInfosByUserId(userId);

            if (getUserInfoResult.IsError)
            {
                throw new ApplicationException(getUserInfoResult.ErrorMessage);
            }
            else if (getUserInfoResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, getUserInfoResult.ErrorMessage));
            }
            else
                return Ok(getUserInfoResult.Data);
        }
    }
}