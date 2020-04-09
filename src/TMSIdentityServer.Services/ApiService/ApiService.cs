using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using IdentityModel;
using IdentityServer4.EntityFramework.Mappers;
using IdentityServer4.Models;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.DataAccess.Repositories.Interfaces;
using TMSIdentityServer.Shared.Mapper;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Services.ApiService
{
    //todo return the Full apiResource info in the future not only ApiResourceResponse
    public class ApiService : IApiService
    {
        private readonly IApiRepository _apiRepertory;
        private readonly IClientRepository _clientRepertory;
        private readonly ILogger<ApiService> _logger;

        public ApiService(IApiRepository apiRepertory,
            ILogger<ApiService> logger,
            IClientRepository clientRepertory)
        {
            _apiRepertory = apiRepertory;
            _logger = logger;
            _clientRepertory = clientRepertory;
        }

        public async Task<ServiceResult<IEnumerable<ApiResourceResponse>>> GetApiList()
        {
            var getApiListResult = await _apiRepertory.GetApiList();

            if (getApiListResult.IsError)
            {
                _logger.LogError($"GetApiByName, an error happened : [{getApiListResult.ErrorMessage}]");
                return ServiceResult<IEnumerable<ApiResourceResponse>>.Error(getApiListResult.ErrorMessage);
            }
            else
                return ServiceResult<IEnumerable<ApiResourceResponse>>.Ok(getApiListResult.Entity.Select(x => ApiMapper.Map(x.ToModel())).ToList());
        }

        public async Task<ServiceResult<IEnumerable<string>>> GetApisNameList(CancellationToken ct)
        {
            var repertoryResult = await _apiRepertory.GetApisName(ct);
            
            if(repertoryResult.IsError)
                _logger.LogError($"GetApisNameList, an error happened : [{repertoryResult.IsError}]");

            return ServiceResult<IEnumerable<string>>.FromRepositoryActionResult(repertoryResult);
        }

        public async Task<ServiceResult<ApiResourceResponse>> GetApiByName(string apiName, CancellationToken ct)
        {
            var getApiByNameResult = await _apiRepertory.GetApiByName(apiName, ct);

            if (getApiByNameResult.IsError)
            {
                _logger.LogError($"GetApiByName, an error happened : [{getApiByNameResult.ErrorMessage}]");
                return ServiceResult<ApiResourceResponse>.Error(getApiByNameResult.ErrorMessage);
            }
            else if (getApiByNameResult.IsNotFound)
            {
                _logger.LogWarning($"GetApiByName, no api found for api name : [{apiName}]");
                return ServiceResult<ApiResourceResponse>.NotFound(getApiByNameResult.ErrorMessage);
            }
            else
                return ServiceResult<ApiResourceResponse>.Ok(ApiMapper.Map(getApiByNameResult.Entity.ToModel()));
        }

        public async Task<ServiceResult<ApiResourceResponse>> CreateNewApi(string apiName,
            string apiDisplayName,
            CancellationToken ct)
        {
            var newApi = new ApiResource(apiName, apiDisplayName)
            {
                UserClaims = { JwtClaimTypes.Role }
            };

            var doApiAlreadyExist = await _apiRepertory.GetApiByName(apiName, ct);

            if (doApiAlreadyExist.IsError)
            {
                _logger.LogError($"GetApiByName, an error happened in GetApiByName : [{doApiAlreadyExist.ErrorMessage}]");
                return ServiceResult<ApiResourceResponse>.Error(doApiAlreadyExist.ErrorMessage);
            }
            else if (doApiAlreadyExist.IsOk)
            {
                _logger.LogWarning($"GetApiByName, tried to create an already existing api with name : [{apiName}] : error message =  [{doApiAlreadyExist.ErrorMessage}]");
                return ServiceResult<ApiResourceResponse>.Conflict(doApiAlreadyExist.ErrorMessage);
            }

            var createApiResult = await _apiRepertory.CreateApi(newApi.ToEntity());

            if (createApiResult.IsError)
            {
                _logger.LogError($"CreateNewApi: an error happened in CreateApi : [{createApiResult.ErrorMessage}]");
                return ServiceResult<ApiResourceResponse>.Error(createApiResult.ErrorMessage);
            }

            var getCreatedApi = await _apiRepertory.GetApiByName(apiName, ct);

            if (getCreatedApi.IsError)
            {
                _logger.LogError($"CreateNewApi, an error happened in GetApiByName : [{getCreatedApi.ErrorMessage}]");
                return ServiceResult<ApiResourceResponse>.Error(getCreatedApi.ErrorMessage);
            }
            else if (getCreatedApi.IsNotFound)
            {
                _logger.LogError($"CreateNewApi, not found happened in GetApiByName : [{getCreatedApi.ErrorMessage}]");
                return ServiceResult<ApiResourceResponse>.NotFound(getCreatedApi.ErrorMessage);
            }
            else
                return ServiceResult<ApiResourceResponse>.Ok(ApiMapper.Map(getCreatedApi.Entity.ToModel()));
        }

        public async Task<ServiceResultNoData> DeleteApiByName(string scopeName, CancellationToken ct)
        {
            var doApiExist = await _apiRepertory.GetApiByName(scopeName, ct);

            if (doApiExist.IsOk)
            {
                var isApiLinkedToAClientResult = await _clientRepertory.DoClientUseScopeByName(scopeName, ct);

                if (isApiLinkedToAClientResult.IsError)
                {
                    _logger.LogError($"DeleteApiByName, an error happened in DoClientUseScopeByName : [{isApiLinkedToAClientResult.ErrorMessage}]");
                    return ServiceResultNoData.NotFound(doApiExist.ErrorMessage);
                }
                else if (isApiLinkedToAClientResult.IsOk)
                {
                    _logger.LogWarning($"DeleteApiByName, tried to delete an api in use by : [{isApiLinkedToAClientResult.Entity.Count}] clients");
                    return ServiceResultNoData.Conflict("tried to delete an api in use by : [{isApiLinkedToAClientResult.Entity.Count}] clients");
                }

                var deleteApiResult = await _apiRepertory.DeleteApi(doApiExist.Entity);
                
                if(deleteApiResult.IsError)
                    _logger.LogError($"DeleteApiByName, an error happened : [{deleteApiResult.ErrorMessage}]");

                return ServiceResultNoData.FromRepositoryActionResult(deleteApiResult);
            }
            else if (doApiExist.IsNotFound)
            {
                _logger.LogError($"DeleteApiByName, not found happened in GetApiByName : [{doApiExist.ErrorMessage}]");
                return ServiceResultNoData.NotFound(doApiExist.ErrorMessage);
            }
            else
            {
                _logger.LogError($"DeleteApiByName, an error happened : [{doApiExist.ErrorMessage}]");
                return ServiceResultNoData.Error(doApiExist.ErrorMessage);
            }
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
