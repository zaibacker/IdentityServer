using System.ComponentModel.DataAnnotations;

namespace TMSIdentityServer.Web.ViewModels.Api
{
    public class ApiViewModel
    {
        [Required]
        [RegularExpression(@"^[^0-9\s]+$", ErrorMessage = "Api Name must contain only letters and no space")]
        [Display(Name = "Api Name")]
        public string ApiName { get; set; }

        [Required]
        [Display(Name = "Display Name")]
        public string ApiDisplayName { get; set; }

        public string Error { get; set; }
    }
}