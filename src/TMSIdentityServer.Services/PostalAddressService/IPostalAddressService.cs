using System.Collections.Generic;
using System.Threading.Tasks;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Services.PostalAddressService
{
    public interface IPostalAddressService
    {
        Task<ServiceResult<IEnumerable<PrefectureDataObject>>> GetAllPrefecture();

        Task<ServiceResult<IEnumerable<CityDataObject>>> GetCityPerPrefecture(string prefecture);
    }
}