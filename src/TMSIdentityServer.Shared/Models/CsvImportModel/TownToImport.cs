namespace TMSIdentityServer.Shared.Models.CsvImportModel
{
    // ReSharper disable once ClassNeverInstantiated.Global
    public class TownToImport
    {
        public int CityCode { get; set; }

        public string PostalCode { get; set; }

        public string Name { get; set; }

        public string Remarks { get; set; }
    }
}