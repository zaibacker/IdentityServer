using IdentityServer4.Models;

namespace TMSIdentityServer.Web.ViewModels.Error
{
    public class ErrorViewModel
    {
        public ErrorMessage Error { get; set; }

        public string BaseReturnUrl { get; set; } = string.Empty;
    }
}