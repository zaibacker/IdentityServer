using System.Collections.Generic;
using Newtonsoft.Json;
using SendGrid.Helpers.Mail;

namespace TMSIdentityServer.Shared.Models.SerializeObject
{
    public class EmailInfo
    {
        [JsonProperty("to_email")]
        public string ToEmail { get; set; }

        [JsonProperty("to_name")]
        public string ToName { get; set; }

        public EmailAddress To 
            => new EmailAddress(ToEmail, ToName);

        [JsonProperty("from_email")]
        public string FromEmail { get; set; }

        [JsonProperty("from_name")]
        public string FromName { get; set; }

        public EmailAddress From 
            => new EmailAddress(FromEmail, FromName);

        [JsonProperty("template_id")]
        public string TemplateId { get; set; }

        [JsonProperty("template_data")]
        public Dictionary<string, string> TemplateData { get; set; }
    }
}