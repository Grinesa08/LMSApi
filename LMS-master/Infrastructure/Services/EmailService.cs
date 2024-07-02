using EcommerceApplication.Helpers;
using EcommerceApplication.Interfaces;
using Mailjet.Client;
using Mailjet.Client.Resources;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace EcommerceInfrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly MailJetOptions _options;

        public EmailService(IOptions<MailJetOptions> options)
        {
            _options = options.Value;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string htmlContent)
        {
            MailjetClient client = new MailjetClient(_options.ApiKey, _options.ApiSecret);
            MailjetRequest request = new MailjetRequest
            {
                Resource = Send.Resource,
            }
            .Property(Send.FromEmail, "ngrinesa@gmail.com")
            .Property(Send.FromName, "Grinesa")
            .Property(Send.Subject, subject)
            .Property(Send.HtmlPart, htmlContent)
            .Property(Send.Recipients, new JArray {
            new JObject {
                {"Email", toEmail}
            }
            });

            MailjetResponse response = await client.PostAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Failed to send email: {response.GetErrorMessage()}");
            }
        }
    }
}
