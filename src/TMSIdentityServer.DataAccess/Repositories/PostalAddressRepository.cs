using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TMSIdentityServer.DataAccess.DbQueries;
using TMSIdentityServer.DataAccess.Repositories.Interfaces;
using TMSIdentityServer.DataAccess.ResultModel;
using TMSIdentityServer.Shared.Models.Entities;

namespace TMSIdentityServer.DataAccess.Repositories
{
    public class PostalAddressRepository : IPostalAddressRepository
    {
        private readonly PostalAddressDbContext _context;

        public PostalAddressRepository(PostalAddressDbContext context)
        {
            _context = context;
        }

        public async Task<RepertoryResult<IEnumerable<Prefecture>>> GetAllPrefecture()
        {
            try
            {
                var queryResult = await _context.Prefectures
                    .OrderBy(p => p.PrefectureCode)
                    .AsNoTracking()
                    .ToListAsync();

                if (queryResult.Count == 0)
                    return RepertoryResult<IEnumerable<Prefecture>>.NotFound("GetAllPrefecture, no city found");

                return RepertoryResult<IEnumerable<Prefecture>>.Ok(queryResult);
            }
            catch (Exception e)
            {
                return RepertoryResult<IEnumerable<Prefecture>>.Error(e, e.Message);
            }
        }

        public RepertoryResult<Prefecture> GetPrefectureByName(string prefectureName)
        {
            try
            {
                var queryResult =  _context.Prefectures
                    .GetPrefectureByName(prefectureName);

                if (queryResult == null)
                    return RepertoryResult<Prefecture>.NotFound("GetPrefectureByName, no prefecture found");

                return RepertoryResult<Prefecture>.Ok(queryResult);
            }
            catch (Exception e)
            {
                return RepertoryResult<Prefecture>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<IEnumerable<City>>> GetAllCityForUserPrefecture(int prefectureCode)
        {
            try
            {
                var queryResult = await _context.Cities
                    .GetCitiesForPrefecture(prefectureCode)
                    .OrderBy(c => c.CityCode)
                    .AsNoTracking()
                    .ToListAsync();

                if (queryResult.Count == 0)
                    return RepertoryResult<IEnumerable<City>>.NotFound("GetAllCityForUserPrefecture. no city found");

                return RepertoryResult<IEnumerable<City>>.Ok(queryResult);
            }
            catch (Exception e)
            {
                return RepertoryResult<IEnumerable<City>>.Error(e, e.Message);
            }
        }
    }
}