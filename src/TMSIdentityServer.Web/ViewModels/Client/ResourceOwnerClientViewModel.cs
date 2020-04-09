using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using TMSIdentityServer.Shared;

namespace TMSIdentityServer.Web.ViewModels.Client
{
    public class ResourceOwnerClientViewModel
    {
        [Required]
        [Display(Name = "Client Id")]
        public string ClientId { get; set; }

        [Required]
        [Display(Name = "client Name")]
        public string ClientName { get; set; }

        [Display(Name = "secret password")]
        public string ClientSecret { get; set; }

        [Required(ErrorMessage = "At least 1 api is required")]
        public string ClientScope { get; set; }

        [Display(Name = "Client Scope list")]
        public List<SelectListItem> ListOfAvailableScopes { get; set; }

        internal List<string> GetScopeAsList
            => string.IsNullOrEmpty(ClientScope) ? null : JsonConvert.DeserializeObject<List<string>>(ClientScope, GlobalSettings.GetJsonSerializerSettings);

        internal List<SelectListItem> GetApiListAsSelectItemList(IEnumerable<string> apiList)
            => apiList.Select(api => new SelectListItem
            {
                Value = api,
                Text = api,
                Selected = GetScopeAsList != null && GetScopeAsList.Contains(api)
            }).ToList();
    }
}
