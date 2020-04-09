namespace TMSIdentityServer.Shared.Models.Configurations
{
    public class BearerTokenServiceConfig
    {
        public string Address { get; set; }

        public string ClientId { get; set; }

        public string ClientSecret { get; set; }

        public string Scope { get; set; }
    }
}