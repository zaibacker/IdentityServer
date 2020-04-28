using System.ComponentModel.DataAnnotations;

namespace TMSIdentityServer.Shared.Models.Account
{
    public class LoginInputModel
    {
        [Required(ErrorMessage = "メールアドレスは入力必須項目です。")]
        [Display(Name = "メールアドレス", Prompt = "メールアドレス")]
        public string Email { get; set; }

        [Required(ErrorMessage = "パスワードは入力必須項目です。")]
        [Display(Name = "パスワード", Prompt = "パスワード")]
        public string Password { get; set; }

        [Display(Name = "パスワード保存")]
        public bool RememberLogin { get; set; }

        public string ReturnUrl { get; set; }

        public string BaseReturnUrl { get; set; }
    }
}