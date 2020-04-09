namespace TMSIdentityServer.Shared.Models.WebApi.ResponseObject
{
    public class CityDataObject
    {
        public string Name { get; set; }

        public int Code { get; set; }

        public PrefectureDataObject Prefecture { get; set; }
    }
}