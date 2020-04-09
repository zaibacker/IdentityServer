using System.Linq;
using TMSIdentityServer.Shared.Models.Entities;

namespace TMSIdentityServer.DataAccess.DbQueries
{
    internal static class PrefectureQueries
    {
        internal static Prefecture GetPrefectureByName(this IQueryable<Prefecture> prefectures, string prefectureName)
            => prefectures.SingleOrDefault(p => p.PrefectureName == prefectureName);
    }
}