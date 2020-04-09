using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using TMSIdentityServer.Shared;

namespace TMSIdentityServer.Web.ViewModels.Client
{
    public class AuthorizationCodeClientViewModel
    {
        [Required]
        [Display(Name = "Client Id")]
        public string ClientId { get; set; }

        [Required]
        [Display(Name = "client Name")]
        public string ClientName { get; set; }

        [Display(Name = "Client Redirect Urls")]
        public List<SelectListItem> ClientRedirectUrl { get; set; }

        [Required(ErrorMessage = "At least 1 Redirect Url is required")]
        public string ClientRedirectUrls { get; set; }

        [Display(Name = "Client PostLogoutRedirect Urls")]
        public List<SelectListItem> ClientPostLogoutUrl { get; set; }

        [Required(ErrorMessage = "At least 1 PostLogout Redirect url is required")]
        public string ClientPostLogoutUrls { get; set; }

        [Display(Name = "Client Cors Origins")]
        public List<SelectListItem> OriginCorUrl { get; set; }

        [Required(ErrorMessage = "At least 1 Origin Cor Url is required")]
        public string OriginCorUrls { get; set; }

        [Display(Name = "secret password")]
        public string ClientSecret { get; set; }

        [Required(ErrorMessage = "At least 1 api is required")]
        public string ClientScope { get; set; }

        [Display(Name = "Client Scope list")]
        public List<SelectListItem> ListOfAvailableScopes { get; set; }
    
        internal IReadOnlyList<string> GetScopeAsList
            => string.IsNullOrEmpty(ClientScope) ? null : JsonConvert.DeserializeObject<List<string>>(ClientScope, GlobalSettings.GetJsonSerializerSettings);

        internal IReadOnlyList<string> GetRedirectUrlsAsList
            => string.IsNullOrEmpty(ClientRedirectUrls) ? null : JsonConvert.DeserializeObject<List<string>>(ClientRedirectUrls, GlobalSettings.GetJsonSerializerSettings);

        internal List<SelectListItem> GetRedirectUrlsAsSelectItemList
            => GetRedirectUrlsAsList == null ? new List<SelectListItem>() : new List<SelectListItem>(GetRedirectUrlsAsList.Select(url => new SelectListItem { Text = url, Value = url, Selected = true }));
        
        internal IReadOnlyList<string> GetPostLogoutUrlsAsList
            => string.IsNullOrEmpty(ClientPostLogoutUrls) ? null : JsonConvert.DeserializeObject<List<string>>(ClientPostLogoutUrls, GlobalSettings.GetJsonSerializerSettings);

        internal List<SelectListItem> GetPostLogoutUrlsAsSelectItemList
            => GetPostLogoutUrlsAsList == null ? new List<SelectListItem>() : new List<SelectListItem>(GetPostLogoutUrlsAsList.Select(url => new SelectListItem { Text = url, Value = url, Selected = true }));
        
        internal IReadOnlyList<string> GetOriginCorUrlsAsList
            => string.IsNullOrEmpty(OriginCorUrls) ? null : JsonConvert.DeserializeObject<List<string>>(OriginCorUrls, GlobalSettings.GetJsonSerializerSettings);

        internal List<SelectListItem> GetOriginCorUrlsAsSelectItemList
            => GetOriginCorUrlsAsList == null ? new List<SelectListItem>() : new List<SelectListItem>(GetOriginCorUrlsAsList.Select(url => new SelectListItem { Text = url, Value = url, Selected = true }));
        
        internal List<SelectListItem> GetApiListAsSelectItemList(IEnumerable<string> apiList)
            => apiList.Select(api => new SelectListItem
            {
                Value = api,
                Text = api,
                Selected = GetScopeAsList != null && GetScopeAsList.Contains(api)
            }).ToList();
    }
}