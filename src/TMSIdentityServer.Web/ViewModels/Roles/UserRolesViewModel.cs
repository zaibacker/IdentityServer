using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using TMSIdentityServer.Shared;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Web.ViewModels.Roles
{
    public class UserRolesViewModel
    {
        public string UserName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "At least 1 role is required")]
        public string RolesList { get; set; }

        [Display(Name = "Roles list")]
        public List<SelectListItem> ListOfRoles { get; set; }

        public int PageNumber { get; set; }
        
        internal List<string> GetRoleAsList
            => string.IsNullOrEmpty(RolesList) ? null : JsonConvert.DeserializeObject<List<string>>(RolesList, GlobalSettings.GetJsonSerializerSettings);

        internal List<SelectListItem> GetListOfAvailableRoles(IEnumerable<Role> roleList)
            => roleList.Select(role => new SelectListItem
            {
                Text = role.Name,
                Value = role.Name,
                Selected = GetRoleAsList != null && GetRoleAsList.Contains(role.Name)
            }).ToList();
    }
}
