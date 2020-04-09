using TMSIdentityServer.Shared.Models.CsvImportModel;
using TMSIdentityServer.Shared.Models.Entities;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Shared.Mapper
{
    public static class CityMapper
    {
        public static City SeedingMap(CityToImport city, Prefecture prefToLink)
        {
            return new City
            {
                CityCode = city.Code,
                CityName = city.Name,
                Prefecture = prefToLink
            };
        }

        public static CityDataObject Map(City city)
        {
            return new CityDataObject
            {
                Code = city.CityCode,
                Name = city.CityName,
                Prefecture = PrefectureMapper.Map(city.Prefecture)
            };
        }
    }
}