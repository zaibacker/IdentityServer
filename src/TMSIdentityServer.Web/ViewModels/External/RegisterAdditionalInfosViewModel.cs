using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using TMSIdentityServer.Shared;
using TMSIdentityServer.Shared.Helpers.CustomValidation;

namespace TMSIdentityServer.Web.ViewModels.External
{
    public class RegisterAdditionalInfosViewModel
    {
        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [StringLength(100, ErrorMessage = "{0}の文字数は{1}以下に設定してください。")]
        [RegularExpression(@"^[a-zA-Z0-9-._@+]*$", ErrorMessage = "ユーザー名に使用できるのは文字と数字です。")]
        [Remote("IsUserNameAvailable", "CustomValidation", HttpMethod = "POST", ErrorMessage = "このユーザー名は既に使用されています。")]
        [Display(Name = "ユーザー名")]
        public string Username { get; set; }

        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [StringLength(100, ErrorMessage = "{0}の文字数は{1}以下に設定してください。")]
        [Display(Name = "名")]
        public string GivenName { get; set; }

        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [StringLength(100, ErrorMessage = "{0}の文字数は{1}以下に設定してください。")]
        [Display(Name = "姓")]
        public string FamilyName { get; set; }

        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [StringLength(100, ErrorMessage = "{0}の文字数は{1}以下に設定してください。")]
        [EmailAddress(ErrorMessage = "{0}の入力形式が正しくありません。〇〇@△△の形式で入力してください。")]
        [Remote("IsEmailAvailable", "CustomValidation", HttpMethod = "POST", ErrorMessage = "このメールアドレスは既に使用されています。")]
        [Display(Name = "メールアドレス")]
        public string Email { get; set; }

        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [Remote("IsValidPhoneNumber", "CustomValidation", HttpMethod = "POST", ErrorMessage = "電話番号の形式で入力してください。")]
        [StringLength(20, ErrorMessage = "{0}の文字数は{1}以下に設定してください。")]
        [Display(Name = "電話番号")]
        public string PhoneNumber { get; set; }
        
        public string ReturnUrl { get; set; }

        public string BaseReturnUrl { get; set; }

        [MustBeTrue(ErrorMessage = "会員規約への同意にチェックをお願いします。")]
        [Display(Name = "会員規約への同意")]
        public bool Agreement { get; set; }

        [MustBeTrue(ErrorMessage = "チェックをお願いします。")]
        [Display(Name = "EmailVerificationAgreement")]
        public bool EmailVerificationAgreement { get; set; }

        public string Provider { get; set; }

        public string ProviderUserId { get; set; }
    }
}

