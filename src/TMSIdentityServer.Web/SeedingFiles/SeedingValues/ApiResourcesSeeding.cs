using System.Collections.Generic;
using IdentityModel;
using IdentityServer4.Models;

namespace TMSIdentityServer.Web.SeedingFiles.SeedingValues
{
    public static class ApiResourcesSeeding
    {
        public static IEnumerable<ApiResource> SeedingList =>
            new List<ApiResource>
            {
                new ApiResource("UserInfosApi", "UserInfosApi")
                {
                    UserClaims = { JwtClaimTypes.Role }
                },
                new ApiResource("TmsPayment", "TmsPayment")
                {
                    UserClaims = { JwtClaimTypes.Role }
                },
                new ApiResource("TmsQuickTicket", "TmsQuickTicket")
                {
                    UserClaims = { JwtClaimTypes.Role }
                },
                new ApiResource("TicketingApi", "TicketingApi")
                {
                    UserClaims = { JwtClaimTypes.Role }
                },
                new ApiResource("ReportAndStatisticsApi", "ReportAndStatisticsApi")
                {
                    UserClaims = { JwtClaimTypes.Role }
                }
            };
    }
}