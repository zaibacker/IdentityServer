using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TMSIdentityServer.Shared;

namespace TMSIdentityServer.Web.ViewModels.SpecificUser
{
    public class SpecificUserViewModel
    {
        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [StringLength(100, ErrorMessage = "Please set the number of characters of {0} to {1} or less.")]
        [Display(Name = "First name")]
        public string GivenName { get; set; }

        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [StringLength(100, ErrorMessage = "Please set the number of characters of {0} to {1} or less.")]
        [Display(Name = "Last name")]
        public string FamilyName { get; set; }

        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [StringLength(100, ErrorMessage = "Please set the number of characters of {0} to {1} or less.")]
        [EmailAddress(ErrorMessage = "The input format of {0} is incorrect. Please enter in the form of 〇〇@△△.")]
        [Remote("IsEmailAvailable", "CustomValidation", HttpMethod = "POST", ErrorMessage = "This email address is already in use.")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Remote("IsValidPhoneNumber", "CustomValidation", HttpMethod = "POST", ErrorMessage = "Please enter a correct phone number.")]
        [StringLength(20, ErrorMessage = "Please set the number of characters of {0} to {1} or less.")]
        [Display(Name = "Phone number")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [StringLength(100, ErrorMessage = "Please set the number of characters of {0} between {1} or  {2}.", MinimumLength = 6)]
        [Remote("CheckPasswordStrength", "CustomValidation", HttpMethod = "POST", ErrorMessage = "Please enter a more complex password.")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [StringLength(100, ErrorMessage = "Please set the number of characters of {0} between {1} or  {2}.", MinimumLength = 6)]
        [Compare("Password", ErrorMessage = "The password entered does not match.")]
        [Display(Name = "Password confirmation")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [Display(Name = "Desired Role")]
        public string DesiredRole { get; set; }

        public List<SelectListItem> RoleList { get; set; }
    }
}