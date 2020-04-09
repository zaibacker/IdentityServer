using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IdentityServer4.EntityFramework.Entities;
using TMSIdentityServer.DataAccess.ResultModel;

namespace TMSIdentityServer.DataAccess.Repositories.Interfaces
{
    public interface IApiRepository
    {
        Task<RepertoryResult<IEnumerable<ApiResource>>> GetApiList();

        Task<RepertoryResultNoData> CreateApi(ApiResource apiToCreate);

        Task<RepertoryResult<IEnumerable<string>>> GetApisName(CancellationToken ct);

        Task<RepertoryResult<ApiResource>> GetApiByName(string apiName, CancellationToken ct);

        Task<RepertoryResultNoData> DeleteApi(ApiResource apiToDelete);
    }
}