using System.Threading.Tasks;

namespace TMSIdentityServer.Services.BearerTokenService
{
    public interface IBearerTokenService
    {
        Task<ServiceResult<string>> GetClientBaseBearerTokenAsync();
    }
}
