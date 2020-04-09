using System.ComponentModel.DataAnnotations;

namespace TMSIdentityServer.Web.ViewModels.Account
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "メールアドレスを入力してください。")]
        [StringLength(100, ErrorMessage = "{0}の文字数は{1}以下に設定してください。")]
        [Display(Name = "メールアドレス:")]
        public string Email { get; set; }

        public string ReturnUrl { get; set; }

        public string BaseReturnUrl { get; set; }

        [Display(Name = "登録されたメールアドレスと一致しません。再入力してください。")]
        public bool IsEmailCorrect { get; set; } = true;
    }
}