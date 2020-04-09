using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.Services.ApiService;
using TMSIdentityServer.Web.ViewModels.Api;

namespace TMSIdentityServer.Web.Controller.Api
{
    [Authorize(Roles = "SuperAdmin")]
    public class ApiController : WebControllerBase<ApiController>
    {
        private readonly IApiService _apiService;

        public ApiController(ILogger<ApiController> logger,
            IApiService apiService)
        : base(logger)
        {
            _apiService = apiService;
        }

        [HttpGet]
        public IActionResult ApiManagement()
            => View();

        [HttpGet]
        public IActionResult Create()
            => View(new ApiViewModel());

        [HttpGet]
        public async Task<IActionResult> Delete()
        {
            var apiList = await _apiService.GetApiList();

            if (apiList.IsOk)
                return View(apiList.Data);

            return await GoToErrorPage($"Api delete error: {apiList.ErrorMessage}", apiList.ErrorMessage);
        }

        public async Task<IActionResult> Create(ApiViewModel api, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await _apiService.CreateNewApi(api.ApiName, api.ApiDisplayName, ct);

                if (result.IsOk)
                {
                    return RedirectToAction("ApiManagement");
                }

                _logger.LogError($"failed to create a new api with : apiName = {api.ApiName}, apiDisplayName = {api.ApiDisplayName}");
                api.Error = result.ErrorMessage;
            }

            return View(api);
        }

        public async Task<IActionResult> DeleteApiByApiName(string apiName, CancellationToken ct)
        {
            var apiToDelete = await _apiService.DeleteApiByName(apiName, ct);

            if (apiToDelete.IsOk)
                return RedirectToAction("ApiManagement");

            return await GoToErrorPage($"DeleteApiByName error: {apiToDelete.ErrorMessage}", apiToDelete.ErrorMessage + ", please contact the dev team");
        }
    }
}