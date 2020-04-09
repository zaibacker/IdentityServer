namespace TMSIdentityServer.Shared.Models.Configurations
{
    public class SendGridConfig
    {
        public string SendGridApiKey { get; set; }

        public string ResetPasswordTemplateId { get; set; }

        public string ConfirmEmailToken { get; set; }
    }
}