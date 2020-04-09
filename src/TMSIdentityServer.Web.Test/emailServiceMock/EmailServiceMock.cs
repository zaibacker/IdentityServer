using System.Threading.Tasks;
using TMSIdentityServer.Services;
using TMSIdentityServer.Services.EmailService;

namespace TMSIdentityServer.Web.Test.emailServiceMock
{
    public class EmailServiceMock : IEmailService
    {
        //we don't want to send any email or call the sendGrid so this is a basic
        //mock to avoid it
        public async Task<ServiceResultNoData> SendEmailAsync(string userEmail, string userName, string templateId, string callBackUrl)
        {
            await Task.Delay(200);
            return ServiceResultNoData.Ok();
        }
    }
}
