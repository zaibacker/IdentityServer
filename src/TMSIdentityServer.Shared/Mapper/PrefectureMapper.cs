using TMSIdentityServer.Shared.Models.CsvImportModel;
using TMSIdentityServer.Shared.Models.Entities;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Shared.Mapper
{
    public static class PrefectureMapper
    {
        public static Prefecture SeedingMap(PrefectureToImport prefecture)
        {
            return new Prefecture
            {
                PrefectureCode = prefecture.Code,
                PrefectureName = prefecture.Name
            };
        }

        public static PrefectureDataObject Map(Prefecture prefecture)
        {
            return new PrefectureDataObject
            {
                Code = prefecture.PrefectureCode,
                Name = prefecture.PrefectureName
            };
        }
    }
}
