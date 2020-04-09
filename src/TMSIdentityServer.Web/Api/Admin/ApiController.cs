using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.Services.ApiService;
using TMSIdentityServer.Shared.Models.WebApi.RequestObject;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Web.Api.Admin
{
    [Route("api/v{version:apiVersion}/Admin/Api")]
    public class ApiController : AdminApiControllerBase
    {
        private readonly ILogger<ApiController> _logger;
        private readonly IApiService _apiService;

        public ApiController(ILogger<ApiController> logger,
            IApiService apiService)
        {
            _logger = logger;
            _apiService = apiService;
        }

        /// <summary>
        /// Get list of available apis(Scopes)
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("List")]
        [ProducesResponseType(typeof(IEnumerable<ApiResourceResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetApiList()
        {
            _logger.LogInformation("[Admin] GetApiList started");
            
            var getApiListResult = await _apiService.GetApiList();

            if (getApiListResult.IsError)
            {
                throw new ApplicationException(getApiListResult.ErrorMessage);
            }
            else
                return Ok(getApiListResult.Data);
        }

        /// <summary>
        /// Get api info By Name
        /// </summary>
        /// <param name="apiName"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("{apiName}", Name = "GetApiByName")]
        [ProducesResponseType(typeof(ApiResourceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetApiByName([FromRoute] string apiName, CancellationToken ct)
        {
            _logger.LogInformation("[Admin] GetApiList started");

            var getApiByNameResult = await _apiService.GetApiByName(apiName, ct);

            if (getApiByNameResult.IsError)
            {
                throw new ApplicationException(getApiByNameResult.ErrorMessage);
            }
            else if (getApiByNameResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, getApiByNameResult.ErrorMessage));
            }
            else
                return Ok(getApiByNameResult.Data);
        }

        /// <summary>
        /// Add a new api(Scope) to identity server (user claims aren't used for now, need to wait further update)
        /// </summary>
        /// <param name="apiToCreate">By default ApiDisplayName will be the same as ApiName if not specified</param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Create")]
        [ProducesResponseType(typeof(ApiResourceResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateNewApi([FromBody] CreateApiRequest apiToCreate, CancellationToken ct)
        {
            _logger.LogInformation("[Admin] CreateNewApi started");

            //todo integrate the desired claimed user claims during the api creation
            var createApiResult = await _apiService.CreateNewApi(apiToCreate.ApiNameToCreate, apiToCreate.GetApiDisplayName, ct);

            if (createApiResult.IsError)
            {
                throw new ApplicationException(createApiResult.ErrorMessage);
            }
            else if (createApiResult.IsConflict)
            {
                return Conflict(new ApiCallErrorResponse(StatusCodes.Status409Conflict, createApiResult.ErrorMessage));
            }
            else
                return CreatedAtRoute(nameof(GetApiByName), new { version = "1", apiName = createApiResult.Data.ApiName }, createApiResult.Data);
        }

        /// <summary>
        /// Delete an existing api(Scope) from identity server
        /// </summary>
        /// <param name="apiToDelete"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("Delete")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> DeleteApi([FromBody] DeleteApiRequest apiToDelete, CancellationToken ct)
        {
            _logger.LogInformation($"[Admin] DeleteApi started for api [{apiToDelete.ApiToDelete}]");

            var deleteApiResult = await _apiService.DeleteApiByName(apiToDelete.ApiToDelete, ct);

            if (deleteApiResult.IsError)
            {
                throw new ApplicationException(deleteApiResult.ErrorMessage);
            }
            else if (deleteApiResult.IsConflict)
            {
                return Conflict(new ApiCallErrorResponse(StatusCodes.Status409Conflict, deleteApiResult.ErrorMessage));
            }
            else if (deleteApiResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, deleteApiResult.ErrorMessage));
            }
            else
                return NoContent();
        }
    }
}