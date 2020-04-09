namespace TMSIdentityServer.Shared.Models.Account
{
    public class LogoutModel : LogoutInputModel
    {
        public bool ShowLogoutPrompt { get; set; }

        public string ReturnUrl { get; set; }
    }
}
