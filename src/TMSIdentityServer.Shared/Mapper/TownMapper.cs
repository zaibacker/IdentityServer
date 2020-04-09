using TMSIdentityServer.Shared.Models.CsvImportModel;
using TMSIdentityServer.Shared.Models.Entities;

namespace TMSIdentityServer.Shared.Mapper
{
    public static class TownMapper
    {
        public static Town SeedingMap(TownToImport town, City cityToLink)
        {
            return new Town
            {
                PostalCode = town.PostalCode,
                TownName = town.Name,
                Note = town.Remarks,
                City = cityToLink
            };
        }
    }
}