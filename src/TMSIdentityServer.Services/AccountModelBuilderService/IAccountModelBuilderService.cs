using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using TMSIdentityServer.Shared.Models.Account;

namespace TMSIdentityServer.Services.AccountModelBuilderService
{
    public interface IAccountModelBuilderService
    {
        Task<LoginModel> BuildLoginModel(string returnUrl);

        Task<LoginModel> BuildLoginModel(LoginInputModel model);

        Task<LogoutModel> BuildLogoutModel(string logoutId, ClaimsPrincipal user);

        Task<LoggedOutModel> BuildLoggedOutModel(string logoutId, ClaimsPrincipal user, HttpContext httpContext);
    }
}