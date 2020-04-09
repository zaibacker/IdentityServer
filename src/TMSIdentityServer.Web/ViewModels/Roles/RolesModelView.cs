using System.ComponentModel.DataAnnotations;

namespace TMSIdentityServer.Web.ViewModels.Roles
{
    public class RolesModelView
    {
        [Required]
        [Display(Name = "RoleName")]
        public string RoleName { get; set; }
    }
}