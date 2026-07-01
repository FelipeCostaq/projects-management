using DotNetEnv;
using SendGrid;
using SendGrid.Helpers.Mail;
using System;
using System.Threading.Tasks;

namespace gerenciador_projetos.Services
{
    public class SendGridEmailService : IEmailService
    {
        private readonly SendGridClient _client;
        private readonly string _fromEmail;
        private readonly string _fromName;

        public SendGridEmailService(IConfiguration configuration)
        {
            if (File.Exists(".env"))
            {
                DotNetEnv.Env.Load();
            }

            var apiKey = Environment.GetEnvironmentVariable("SENDGRID_API_KEY")?.Trim();

            if (string.IsNullOrEmpty(apiKey))
            {
                throw new InvalidOperationException("SendGrid ApiKey não configurada. Configure a variável de ambiente 'SENDGRID_API_KEY'.");
            }

            _client = new SendGridClient(apiKey);
            _fromEmail = "felipe.siqueira@timeware.com.br";
            _fromName = "TIMEWARE - GESTÃO DE AGENDAS";
        }

        public async Task<bool> SendEmailAsync(string to, string toName, string subject, string plainTextContent, string htmlContent)
        {
            try
            {
                var from = new EmailAddress(_fromEmail, _fromName);
                var toAddress = new EmailAddress(to, toName);
                var msg = MailHelper.CreateSingleEmail(from, toAddress, subject, plainTextContent, htmlContent);

                var response = await _client.SendEmailAsync(msg);

                return response.StatusCode == System.Net.HttpStatusCode.Accepted;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Erro ao enviar email: {ex.Message}");
                return false;
            }
        }
    }
}