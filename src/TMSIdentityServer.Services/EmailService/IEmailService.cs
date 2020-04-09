using System.Threading.Tasks;

namespace TMSIdentityServer.Services.EmailService
{
    public interface IEmailService
    {
        Task<ServiceResultNoData> SendEmailAsync(string userEmail, string userName, string templateId, string callBackUrl);
    }
}