using System.Linq;
using IdentityModel;
#if DEBUG
using Microsoft.AspNetCore.Authorization;
#endif
using Microsoft.AspNetCore.Mvc;

namespace TMSIdentityServer.Web.Api
{
    [ApiController]
#if DEBUG
    [AllowAnonymous]
#endif
    public abstract class ApiControllerBase : ControllerBase
    {
        protected string UserId
            => Request.HttpContext?.User.Claims.SingleOrDefault(c => c.Type == JwtClaimTypes.Subject)?.Value;
        
        protected string GetCallBackUrl(string actionName, string controllerName, object valueObject)
            => Url.Action(actionName, controllerName, valueObject, HttpContext.Request.Scheme);
    }
}