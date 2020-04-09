using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TMSIdentityServer.Web.Api.Admin
{
    [ApiVersion("1.0")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin, AdminPg, SuperAdmin")]
    public class AdminApiControllerBase : ApiControllerBase
    {
    }
}