using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using TMSIdentityServer.Shared.Models.Entities;

[assembly: InternalsVisibleTo("TMSIdentityServer.DataAccess.Test")]
namespace TMSIdentityServer.DataAccess.DbQueries
{
    internal static class CityQueries
    {
        internal static IQueryable<City> GetCitiesForPrefecture(this IQueryable<City> cities, int prefectureCode)
                => cities.Where(p => p.Prefecture.PrefectureCode == prefectureCode)
                    .Include(c => c.Prefecture);
    }
}
