using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using TMSIdentityServer.Shared;
using TMSIdentityServer.Shared.Helpers.CustomValidation;

namespace TMSIdentityServer.Web.ViewModels.Account
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [StringLength(20, ErrorMessage = "{0}の文字数は{2}以上で{1}以下に設定してください。", MinimumLength = 2)]
        [Remote("IsUserNameAvailable", "CustomValidation", HttpMethod = "POST", ErrorMessage = "このユーザー名は既に使用されています。")]
        [Display(Name = "ユーザー名", Prompt = "ユーザー名*")] 
        [RegularExpression("^[^~`!@#$%&() ='´{}<>^%\\[\\]\\:;,\\.\\/<>\\\\*\\+\\?$]*$", ErrorMessage = "特殊文字とスペースは不可です。")]
        public string Username { get; set; }
        
        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [StringLength(50, ErrorMessage = "{0}の文字数は{1}以下に設定してください。")]
        [EmailAddress(ErrorMessage = "{0}の入力形式が正しくありません。〇〇@△△の形式で入力してください。")]
        [Remote("IsEmailAvailable", "CustomValidation", HttpMethod = "POST", ErrorMessage = "このメールアドレスは既に使用されています。")]
        [Display(Name = "メールアドレス", Prompt = "メールアドレス*")]
        public string Email { get; set; }

        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [StringLength(25, ErrorMessage = "{0}の文字数は{2}以上で{1}以下に設定してください。", MinimumLength = 1)]
        [Display(Name = "名", Prompt = "名*")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [StringLength(25, ErrorMessage = "{0}の文字数は{2}以上で{1}以下に設定してください。", MinimumLength = 1)]
        [Display(Name = "姓", Prompt = "姓*")]
        public string LastName { get; set; }

        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [StringLength(7, ErrorMessage = "{0}の文字数は{1}以下に設定してください。")]
        [RegularExpression("^[0-9]{7}$", ErrorMessage = "ハイフンなしの郵便番号を入力してください。 ")]
        [Display(Name = "郵便番号​", Prompt = "郵便番号*")]
        public string PostalCode { get; set; }

        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [StringLength(20, ErrorMessage = "{0}の文字数は{1}以下に設定してください。")]
        [Display(Name = "電話番号", Prompt = "電話番号*")]
        [Phone]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = ConstantValues.IsRequiredField)]

        [RegularExpression(@"^(?=.*\d)(?=.*[a-z])(?!.*\s).{6,100}$", ErrorMessage = "6文字以上の半角英数字・少なくとも1つの数字と小文字。")]
        [StringLength(100, ErrorMessage = "{0}の文字数は{2}以上で{1}以下に設定してください。", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "パスワード", Prompt = "パスワード*")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [StringLength(100, ErrorMessage = "{0}の文字数は{2}以上で{1}以下に設定してください。", MinimumLength = 6)]
        [Compare("Password", ErrorMessage = "入力されたパスワードが一致しません。")]
        [Display(Name = "パスワードの再入力", Prompt = "パスワードの再入力*")]
        public string ConfirmPassword { get; set; }

        public string ReturnUrl { get; set; }

        public string BaseReturnUrl { get; set; } 
        
        [MustBeTrue(ErrorMessage = "会員規約への同意にチェックをお願いします。")]
        [Display(Name = "会員規約への同意")]
        public bool Agreement { get; set; }
    }
}