using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Services.ApiService
{
    public interface IApiService
    {
        Task<ServiceResult<IEnumerable<ApiResourceResponse>>> GetApiList();

        Task<ServiceResult<ApiResourceResponse>> CreateNewApi(string apiName, string apiDisplayName,
            CancellationToken ct);

        Task<ServiceResultNoData> DeleteApiByName(string scopeName, CancellationToken ct);

        Task<ServiceResult<IEnumerable<string>>> GetApisNameList(CancellationToken ct);

        Task<ServiceResult<ApiResourceResponse>> GetApiByName(string apiName, CancellationToken ct);
    }
}