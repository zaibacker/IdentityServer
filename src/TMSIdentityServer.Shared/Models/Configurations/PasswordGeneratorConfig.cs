namespace TMSIdentityServer.Shared.Models.Configurations
{
    public class PasswordGeneratorConfig
    {
        public int PasswordLength { get; set; }
        
        public int NumberOfNonAlphanumericCharacters { get; set; }
    }
}
