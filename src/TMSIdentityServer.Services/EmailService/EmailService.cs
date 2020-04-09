using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using EnsureThat;
using Microsoft.Extensions.Logging;
using SendGrid;
using SendGrid.Helpers.Mail;
using TMSIdentityServer.Shared.Models.Configurations;
using TMSIdentityServer.Shared.Models.SerializeObject;

namespace TMSIdentityServer.Services.EmailService
{
    public class EmailService : IEmailService
    {
        private readonly string _apiKey;
        private readonly ILogger<EmailService> _logger;

        public EmailService(SendGridConfig config,
            ILogger<EmailService> logger)
        {
            _logger = logger;
            _apiKey = config.SendGridApiKey;
        }

        public async Task<ServiceResultNoData> SendEmailAsync(string userEmail, string userName, string templateId,
                                                            string callBackUrl)
        {
            EnsureArg.IsNotNull(userEmail, nameof(userEmail));
            EnsureArg.IsNotNull(userName, nameof(userName));
            EnsureArg.IsNotNull(templateId, nameof(templateId));
            EnsureArg.IsNotNull(callBackUrl, nameof(callBackUrl));

            var emailInfo = new EmailInfo
            {
                // Response mail address this is fixed.
                FromEmail = "support@sun-a.com",
                FromName = "株式会社三栄",

                // End user's mail
                ToEmail = userEmail,
                ToName = userName,

                // template Id for TTT_PASSWORD_RESET // this is for staging.
                TemplateId = templateId,

                TemplateData = new Dictionary<string, string>
                {
                    { "userName", userName },
                    { "passwordResetUrl", callBackUrl },
                    { "appPhone", "TEL：045-227-8855（10：00～18：00）" }
                }
            };

            var client = new SendGridClient(_apiKey);

            try
            {
                var msg = MailHelper.CreateSingleTemplateEmail(emailInfo.From, emailInfo.To, emailInfo.TemplateId, emailInfo.TemplateData);

                var response = await client.SendEmailAsync(msg);

                if (response.StatusCode != HttpStatusCode.Accepted)
                {
                    _logger.LogError($"SendEmailAsync, an error happened : [{response.Body.ReadAsStringAsync()}]");
                    return ServiceResultNoData.Error(await response.Body.ReadAsStringAsync());
                }
            }
            catch (Exception e)
            {
                _logger.LogError($"SendEmailAsync, an error happened : [{e.Message}]");
                return ServiceResultNoData.Error(e.Message);
            }
            
            return ServiceResultNoData.Ok();
        }
    }
}