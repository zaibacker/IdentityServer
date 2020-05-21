using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TMSIdentityServer.Shared;

namespace TMSIdentityServer.Web.Api.Store
{
    [ApiVersion("1.0")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(AuthenticationSchemes = "Bearer", Roles = "StoreManager, SuperAdmin")]
    public class StoreApiControllerBase : ApiControllerBase
    {
        protected string StoreId
            => Request.HttpContext?.User.Claims.SingleOrDefault(c => c.Type == CustomJwtClaimTypes.StoreId)?.Value;
    }
}