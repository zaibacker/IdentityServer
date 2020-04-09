using TMSIdentityServer.Services.Helpers.Pagination;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Web.ViewModels.Roles
{
    public class UserRoleManagementModelView
    {
        public PagedList<UserSearchInfos> Pages { get; set; }

        public string SearchValue { get; set; }

        public string PageNumber { get; set; }
    }
}
