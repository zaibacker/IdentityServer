using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json;

namespace TMSIdentityServer.Shared
{
    public static class GlobalSettings
    {
        public static IList<CultureInfo> GetSupportedCultureList
            => new List<CultureInfo>
            {
                new CultureInfo("ja"),//todo load this from app settings
                new CultureInfo("en"),
                new CultureInfo("zh")
            };

        public static CultureInfo DefaultCulture
            => new CultureInfo("ja-JP");

        public static string GetApiCallUrl()
            => "/api/v1/Admin/Users/Search?pageNumber=";

        public static JsonSerializerSettings GetJsonSerializerSettings
            => new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
                MissingMemberHandling = MissingMemberHandling.Ignore
            };
    }
}
