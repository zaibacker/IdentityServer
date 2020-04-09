using System.ComponentModel.DataAnnotations;
using TMSIdentityServer.Shared;

namespace TMSIdentityServer.Web.ViewModels.Account
{
    public class ResetPasswordViewModel
    {
        [Required]
        public string UserId { get; set; }

        [Required]
        public string Code { get; set; }

        [Required(ErrorMessage = ConstantValues.IsRequiredField)]
        [StringLength(20, ErrorMessage = "{0}の文字数は{2}以上で{1}以下に設定してください。", MinimumLength = 6)]
        [RegularExpression(@"^(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?!.*\s).{6,100}$", ErrorMessage = "より複雑なパスワードを入力してください。")]
        [DataType(DataType.Password)]
        [Display(Name = "新しいパスワード")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "新しいパスワードの再入力")]
        [StringLength(20, ErrorMessage = "{0}の文字数は{2}以上で{1}以下に設定してください。", MinimumLength = 6)]
        [Compare("Password", ErrorMessage = "入力されたパスワードが一致しません。")]
        public string ConfirmPassword { get; set; }
    }
}