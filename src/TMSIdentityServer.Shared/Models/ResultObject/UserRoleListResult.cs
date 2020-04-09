using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TMSIdentityServer.Shared.Models.ResultObject
{
    public class UserRoleListResult
    {
        public List<SelectListItem> UserRoleList { get; }

        public string UserName { get; }

        public UserRoleListResult(List<SelectListItem> userRoleList, string userName)
        {
            UserName = userName;
            UserRoleList = userRoleList;
        }
    }
}