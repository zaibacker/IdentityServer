using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.Services.Helpers.Pagination;
using TMSIdentityServer.Services.UserService;
using TMSIdentityServer.Shared.Models.WebApi.RequestObject;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Web.Api.Store
{
    [Route("api/v{version:apiVersion}/Store")]
    public class StoreManagerController : StoreApiControllerBase
    {
        private readonly ILogger<StoreManagerController> _logger;
        private readonly IUserService _userService;

        public StoreManagerController(ILogger<StoreManagerController> logger,
            IUserService userService)
        {
            _logger = logger;
            _userService = userService;
        }

        /// <summary>
        /// Create a new Store Manager Account
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("create")]
        [ProducesResponseType(typeof(UserInfos), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> StoreCreateNewStoreManager(CreateStoreManagerRequest request)
        {
            _logger.LogInformation("[Admin] StoreCreateNewStoreManager started");

            var createStoreManagerResult = await _userService.CreateStoreManagerAsync(request, StoreId);

            if (createStoreManagerResult.IsError)
            {
                throw new ApplicationException(createStoreManagerResult.ErrorMessage);
            }
            else if (createStoreManagerResult.IsConflict)
            {
                return Conflict(new ApiCallErrorResponse(StatusCodes.Status409Conflict, createStoreManagerResult.ErrorMessage));
            }
            else
                return CreatedAtAction("GetUserInfosAsync", "StoreManager", new { version = "1", userId = createStoreManagerResult.Data.UserId }, createStoreManagerResult.Data);
        }

        /// <summary>
        /// Get list of store managers
        /// </summary>
        /// <param name="pageNumber"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("List")]
        [ProducesResponseType(typeof(PagedList<UserSearchInfos>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> GetAllStoreManagers(int pageNumber = 1)
        {
            _logger.LogInformation($"[Store] GetAllStoreManagers started with store id [{StoreId}]");

            if (pageNumber <= 0 || string.IsNullOrEmpty(StoreId))
            {
                _logger.LogWarning($"GetAllStoreManagers, called with an negative or 0 page number [{pageNumber}] or empty store id");
                return UnprocessableEntity(new ApiCallErrorResponse(StatusCodes.Status422UnprocessableEntity, $"GetAllStoreManagers, called with an negative or 0 page number [{pageNumber}] or empty store id"));
            }

            var getAllStoreManagerForStoreIdResult = await _userService.GetAllStoreManagerByStoreId(pageNumber, StoreId);

            if (getAllStoreManagerForStoreIdResult.IsError)
            {
                throw new ApplicationException(getAllStoreManagerForStoreIdResult.ErrorMessage);
            }
            else
                return Ok(getAllStoreManagerForStoreIdResult.Data);
        }

        /// <summary>
        /// Update StoreManager Infos
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPatch]
        [Route("Update/{userId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> StoreChangeStoreManagerDetails([FromRoute]string userId,
            [FromBody] UpdateStoreManagerRequest request)
        {
            _logger.LogInformation($"[Store] trying to change user info for user : [{userId}] and store id [{StoreId}]");

            if (request.HasAllPropertiesEmpty())
            {
                _logger.LogWarning($"StoreChangeStoreManagerDetails, no new values been passed to update the user with id : [{userId}]");
                return UnprocessableEntity(new ApiCallErrorResponse(StatusCodes.Status422UnprocessableEntity, "No new infos are passed, please give at least 1 new value to update"));
            }

            var updateStoreManagerResult = await _userService.ChangeStoreManagerInfos(userId, StoreId, request);

            if (updateStoreManagerResult.IsError)
            {
                throw new ApplicationException(updateStoreManagerResult.ErrorMessage);
            }
            else if (updateStoreManagerResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, updateStoreManagerResult.ErrorMessage));
            }
            else if (updateStoreManagerResult.IsConflict)
            {
                return Conflict(new ApiCallErrorResponse(StatusCodes.Status404NotFound, updateStoreManagerResult.ErrorMessage));
            }
            else
                return NoContent();
        }

        /// <summary>
        ///  Disable Store manager user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpPatch]
        [Route("Disable/{userId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> StoreDisableUser([FromRoute] string userId)
        {
            _logger.LogInformation($"[Store] StoreDisableUser started for User [{userId}] and storeId [{StoreId}]");

            var disableResult = await _userService.DisableStoreManager(userId, StoreId);

            if (disableResult.IsError)
            {
                throw new ApplicationException(disableResult.ErrorMessage);
            }
            else if (disableResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, disableResult.ErrorMessage));
            }
            else if (disableResult.IsConflict)
            {
                return Conflict(new ApiCallErrorResponse(StatusCodes.Status404NotFound, disableResult.ErrorMessage));
            }
            else
                return NoContent();
        }

        /// <summary>
        /// Enable Store manager user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpPatch]
        [Route("Enable/{userId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> StoreEnableUser([FromRoute] string userId)
        {
            _logger.LogInformation($"[Store] StoreEnableUser started for User [{userId}] and storeId [{StoreId}]");

            var enableResult = await _userService.EnableStoreManager(userId, StoreId);

            if (enableResult.IsError)
            {
                throw new ApplicationException(enableResult.ErrorMessage);
            }
            else if (enableResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, enableResult.ErrorMessage));
            }
            else if (enableResult.IsConflict)
            {
                return Conflict(new ApiCallErrorResponse(StatusCodes.Status404NotFound, enableResult.ErrorMessage));
            }
            else
                return NoContent();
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
            _logger.LogInformation($"[Store] GetUserInfosAsync started for user [{userId}]");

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