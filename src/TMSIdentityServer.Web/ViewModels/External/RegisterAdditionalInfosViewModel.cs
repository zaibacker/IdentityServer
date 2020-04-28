using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using TMSIdentityServer.Shared;

namespace TMSIdentityServer.Web.ViewModels.External
{
    public class RegisterAdditionalInfosViewModel
    {
        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [StringLength(100, ErrorMessage = "{0}の文字数は{1}以下に設定してください。")]
        [RegularExpression(@"^[a-zA-Z0-9-._@+]*$", ErrorMessage = "ユーザー名に使用できるのは文字と数字です。")]
        [Remote("IsUserNameAvailable", "CustomValidation", HttpMethod = "POST", ErrorMessage = "このユーザー名は既に使用されています。")]
        [Display(Name = "ユーザー名", Prompt = "ユーザー名*")]
        public string Username { get; set; }

        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [StringLength(100, ErrorMessage = "{0}の文字数は{1}以下に設定してください。")]
        [RegularExpression(@"^[a-zA-Z0-9-._@+]*$", ErrorMessage = "ユーザー名に使用できるのは文字と数字です。")]
        [Remote("IsUserNameAvailable", "CustomValidation", HttpMethod = "POST", ErrorMessage = "このユーザー名は既に使用されています。")]
        [Display(Name = "誕生日", Prompt = "誕生日*")]
        public DateTime Birthday { get; set; }

        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [StringLength(100, ErrorMessage = "{0}の文字数は{1}以下に設定してください。")]
        [RegularExpression(@"^[a-zA-Z0-9-._@+]*$", ErrorMessage = "ユーザー名に使用できるのは文字と数字です。")]
        [Remote("IsUserNameAvailable", "CustomValidation", HttpMethod = "POST", ErrorMessage = "このユーザー名は既に使用されています。")]
        [Display(Name = "性別", Prompt = "性別")]
        public string Gender { get; set; }

        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [StringLength(100, ErrorMessage = "{0}の文字数は{1}以下に設定してください。")]
        [EmailAddress(ErrorMessage = "{0}の入力形式が正しくありません。〇〇@△△の形式で入力してください。")]
        [Remote("IsEmailAvailable", "CustomValidation", HttpMethod = "POST", ErrorMessage = "このメールアドレスは既に使用されています。")]
        [Display(Name = "メールアドレス", Prompt = "メールアドレス*")]
        public string Email { get; set; }
        
        public string ReturnUrl { get; set; }

        public string BaseReturnUrl { get; set; }

        public string Provider { get; set; }

        public string ProviderUserId { get; set; }
    }
}

