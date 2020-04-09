using System.ComponentModel.DataAnnotations;

namespace TMSIdentityServer.Shared.Models.Account
{
    public class LoginInputModel
    {
        [Required(ErrorMessage = "ユーザ名は入力必須項目です。")]
        [Display(Name = "メールアドレス")]
        public string Username { get; set; }

        [Required(ErrorMessage = "パスワードは入力必須項目です。")]
        [Display(Name = "パスワード")]
        public string Password { get; set; }

        [Display(Name = "パスワード保存")]
        public bool RememberLogin { get; set; }

        public string ReturnUrl { get; set; }

        public string BaseReturnUrl { get; set; }
    }
}