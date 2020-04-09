using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IdentityServer4.EntityFramework.Entities;
using IdentityServer4.EntityFramework.Interfaces;
using Microsoft.EntityFrameworkCore;
using TMSIdentityServer.DataAccess.DbQueries;
using TMSIdentityServer.DataAccess.Repositories.Interfaces;
using TMSIdentityServer.DataAccess.ResultModel;

namespace TMSIdentityServer.DataAccess.Repositories
{
    public class ApiRepository : IApiRepository
    {
        private readonly IConfigurationDbContext _context;

        public ApiRepository(IConfigurationDbContext context)
        {
            _context = context;
        }

        public async Task<RepertoryResult<IEnumerable<ApiResource>>> GetApiList()
        {
            try
            {
                var apiList = await _context.ApiResources.ToListAsync();

                return RepertoryResult<IEnumerable<ApiResource>>.Ok(apiList);
            }
            catch (Exception e)
            {
                return RepertoryResult<IEnumerable<ApiResource>>.Error(e, "An error occured when trying to query the api List");
            }
        }

        public async Task<RepertoryResult<IEnumerable<string>>> GetApisName(CancellationToken ct)
        {
            try
            {
                var apiList = await _context.ApiResources
                    .GetApiNameList()
                    .ToListAsync(ct);

                return RepertoryResult<IEnumerable<string>>.Ok(apiList);
            }
            catch (Exception e)
            {
                return RepertoryResult<IEnumerable<string>>.Error(e, "An error occured when trying to query the apis name List");
            }
        }

        public async Task<RepertoryResultNoData> CreateApi(ApiResource apiToCreate)
        {
            try
            {
                await _context.ApiResources.AddAsync(apiToCreate);

                var result = await _context.SaveChangesAsync();

                if (result > 0)
                    return RepertoryResultNoData.Ok();

                return RepertoryResultNoData.Error("An error occured, we couldn't create your Api");
            }
            catch (Exception e)
            {
                return RepertoryResultNoData.Error(e, "An error occured when trying to Create an api");
            }
        }

        public async Task<RepertoryResult<ApiResource>> GetApiByName(string apiName, CancellationToken ct)
        {
            try
            {
                var result = await _context.ApiResources
                    .GetApiByName(apiName)
                    .SingleOrDefaultAsync(ct);

                if (result == null)
                    return RepertoryResult<ApiResource>.NotFound($"GetApiByName, the api couldn't be found : [{apiName}]");

                return RepertoryResult<ApiResource>.Ok(result);
            }
            catch (Exception e)
            {
                return RepertoryResult<ApiResource>.Error(e, "An error occured when trying to delete the api :" + apiName);
            }
        }

        public async Task<RepertoryResultNoData> DeleteApi(ApiResource apiToDelete)
        {
            try
            {
                _context.ApiResources.Remove(apiToDelete);

                var result = await _context.SaveChangesAsync();

                if (result > 0)
                    return RepertoryResultNoData.Ok();

                return RepertoryResultNoData.Error("An error occured when trying to delete the api :" + apiToDelete.Name);
            }
            catch (Exception e)
            {
                return RepertoryResultNoData.Error(e, "An error occured when trying to delete the api :" + apiToDelete);
            }
        }
    }
}
