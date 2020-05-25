using System.Linq;
using IdentityModel;
using Microsoft.AspNetCore.Mvc;

namespace TMSIdentityServer.Web.Api
{
    [ApiController]
    public abstract class ApiControllerBase : ControllerBase
    {
        protected string UserId
            => Request.HttpContext?.User.Claims.SingleOrDefault(c => c.Type == JwtClaimTypes.Subject)?.Value;
        
        protected string GetCallBackUrl(string actionName, string controllerName, object valueObject)
            => Url.Action(actionName, controllerName, valueObject, HttpContext.Request.Scheme);
    }
}