using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.DataAccess.Repositories.Interfaces;
using TMSIdentityServer.Shared.Mapper;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Services.PostalAddressService
{
    public class PostalAddressService : IPostalAddressService
    {
        private readonly IPostalAddressRepository _cityPrefectureRepertory;
        private readonly ILogger<PostalAddressService> _logger;

        public PostalAddressService(IPostalAddressRepository cityPrefectureRepertory,
            ILogger<PostalAddressService> logger)
        {
            _cityPrefectureRepertory = cityPrefectureRepertory;
            _logger = logger;
        }

        public async Task<ServiceResult<IEnumerable<PrefectureDataObject>>> GetAllPrefecture()
        {
            var getAllPrefectureResult = await _cityPrefectureRepertory.GetAllPrefecture();

            if(getAllPrefectureResult.IsError)
                _logger.LogError($"GetAllPrefecture, an error happened : [{getAllPrefectureResult.ErrorMessage}]");

            return ServiceResult<IEnumerable<PrefectureDataObject>>.FromRepositoryActionResult(getAllPrefectureResult,
                () => getAllPrefectureResult.Entity.Select(PrefectureMapper.Map));
        }

        public async Task<ServiceResult<IEnumerable<CityDataObject>>> GetCityPerPrefecture(string prefecture)
        {
            var queryPrefecture = _cityPrefectureRepertory.GetPrefectureByName(prefecture);

            if (queryPrefecture.IsOk == false)
            {
                _logger.LogError($"GetPrefectureByName, an error happened : [{queryPrefecture.ErrorMessage}] for prefecture : {prefecture}");
                return ServiceResult<IEnumerable<CityDataObject>>.Error(queryPrefecture.ErrorMessage);
            }

            var citySearchResult = await _cityPrefectureRepertory.GetAllCityForUserPrefecture(queryPrefecture.Entity.PrefectureCode);
            
            if (citySearchResult.IsError)
                _logger.LogError($"GetCityPerPrefecture, an error happened : [{citySearchResult.ErrorMessage}]");

            return ServiceResult<IEnumerable<CityDataObject>>.FromRepositoryActionResult(citySearchResult,
                () => citySearchResult.Entity.Select(CityMapper.Map));
        }
    }
}
