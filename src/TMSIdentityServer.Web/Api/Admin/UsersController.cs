using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.Services.Helpers.Pagination;
using TMSIdentityServer.Services.UserService;
using TMSIdentityServer.Shared.Models.WebApi.RequestObject;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Web.Api.Admin
{
    [Route("api/v{version:apiVersion}/Admin/Users")]
    public class UsersController : AdminApiControllerBase
    {
        private readonly ILogger<UsersController> _logger;
        private readonly IUserService _userService;

        public UsersController(ILogger<UsersController> logger,
            IUserService userService)
        {
            _logger = logger;
            _userService = userService;
        }

        /// <summary>
        /// Search user on userName, id, phoneNumber, Email
        /// </summary>
        /// <param name="searchValue"></param>
        /// <param name="ct"></param>
        /// <param name="pageNumber"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Search")]
        [ProducesResponseType(typeof(PagedList<UserSearchInfos>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> SearchUsers([FromBody] IReadOnlyList<string> searchValue,
            CancellationToken ct,
            int pageNumber = 1)
        {
            _logger.LogInformation("[Admin] SearchUser started");

            if (pageNumber <= 0 || (searchValue != null && searchValue.Any() == false))
            {
                _logger.LogWarning($"SearchUsers, called with an empty or null searchValue parameter or not valid page number [{pageNumber}]");
                return UnprocessableEntity(new ApiCallErrorResponse(StatusCodes.Status422UnprocessableEntity, "SearchUsers, called with an empty or null searchValue parameter"));
            }

            // ReSharper disable once AssignNullToNotNullAttribute
            _logger.LogInformation($"[Admin] search users for page [{pageNumber}] and search values [{string.Join(", ", searchValue)}]");

            var searchUsersResult = await _userService.SearchUser(searchValue, ct, pageNumber);

            if (searchUsersResult.IsError)
            {
                throw new ApplicationException(searchUsersResult.ErrorMessage);
            }
            else
                return Ok(searchUsersResult.Data);
        }

        /// <summary>
        /// Get all Users
        /// </summary>
        /// <param name="ct"></param>
        /// <param name="pageNumber"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("List")]
        [ProducesResponseType(typeof(PagedList<UserSearchInfos>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> GetAllUsers(CancellationToken ct, int pageNumber = 1)
        {
            _logger.LogInformation("[Admin] GetAllUsers started");
            
            if (pageNumber <= 0 )
            {
                _logger.LogWarning($"GetAllUsers, called with an negative or 0 page number [{pageNumber}]");
                return UnprocessableEntity(new ApiCallErrorResponse(StatusCodes.Status422UnprocessableEntity, "SearchUsers, called with an empty or null searchValue parameter"));
            }

            var getAllUsersResult = await _userService.GetAllUsers(pageNumber, ct);
            
            if (getAllUsersResult.IsError)
            {
                throw new ApplicationException(getAllUsersResult.ErrorMessage);
            }
            else
                return Ok(getAllUsersResult.Data);
        }

        /// <summary>
        /// Create new user
        /// </summary>
        /// <param name="createUserRequest"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("create")]
        [ProducesResponseType(typeof(PagedList<UserSearchInfos>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> AdminCreateNewUser(CreateUserRequest createUserRequest)
        {
            _logger.LogInformation("[Admin] GetAllUsers started");
            
            var getAllUsersResult = await _userService.RegisterSpecificUser(createUserRequest.UserName,
                createUserRequest.Email,
                createUserRequest.Password,
                createUserRequest.SelectedRole);

            if (getAllUsersResult.IsError)
            {
                throw new ApplicationException(getAllUsersResult.ErrorMessage);
            }
            else
                return CreatedAtAction("GetUserInfosAsync", "UserInfos", new { version = "1", userId = getAllUsersResult.Data.UserId }, getAllUsersResult.Data);
        }
    }
}