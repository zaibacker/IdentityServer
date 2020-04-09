namespace TMSIdentityServer.Services.PasswordGenerator
{
    public interface IPasswordGeneratorService
    {
        ServiceResult<string> GeneratePassword();
    }
}