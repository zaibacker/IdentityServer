using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TMSIdentityServer.Shared;
using TMSIdentityServer.Shared.Helpers.CustomValidation;

namespace TMSIdentityServer.Web.ViewModels.Account
{
    public class RegisterViewModel
    {
        //Email is the username by default now
        public string Username
            => Email;

        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [StringLength(100, ErrorMessage = "{0}の文字数は{1}以下に設定してください。")]
        [Display(Name = "名")]
        public string GivenName { get; set; }

        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [StringLength(100, ErrorMessage = "{0}の文字数は{1}以下に設定してください。")]
        [Display(Name = "姓")]
        public string FamilyName { get; set; }

        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [Display(Name = "都道府県")]
        public string Prefecture { get; set; }

        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [Display(Name = "市区町村")]
        public string City { get; set; }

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

        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [RegularExpression(@"^(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?!.*\s).{6,100}$", ErrorMessage = "より複雑なパスワードを入力してください。")]
        [StringLength(100, ErrorMessage = "{0}の文字数は{2}以上で{1}以下に設定してください。", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "パスワード")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [StringLength(100, ErrorMessage = "{0}の文字数は{2}以上で{1}以下に設定してください。", MinimumLength = 6)]
        [Compare("Password", ErrorMessage = "入力されたパスワードが一致しません。")]
        [Display(Name = "パスワードの再入力")]
        public string ConfirmPassword { get; set; }

        public string ReturnUrl { get; set; }

        public string BaseReturnUrl { get; set; }

        [MustBeTrue(ErrorMessage = "会員規約への同意にチェックをお願いします。")]
        [Display(Name = "会員規約への同意")]
        public bool Agreement { get; set; }

        [MustBeTrue(ErrorMessage = "チェックをお願いします。")]
        public bool EmailVerificationAgreement { get; set; }

        public IReadOnlyList<SelectListItem> PrefectureList { get; set; }
    }
}