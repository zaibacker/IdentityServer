using System.Collections.Generic;
using System.Threading.Tasks;
using TMSIdentityServer.DataAccess.ResultModel;
using TMSIdentityServer.Shared.Models.Entities;

namespace TMSIdentityServer.DataAccess.Repositories.Interfaces
{
    public interface IPostalAddressRepository
    {
        Task<RepertoryResult<IEnumerable<City>>> GetAllCityForUserPrefecture(int prefectureCode);

        Task<RepertoryResult<IEnumerable<Prefecture>>> GetAllPrefecture();
        RepertoryResult<Prefecture> GetPrefectureByName(string prefectureName);
    }
}