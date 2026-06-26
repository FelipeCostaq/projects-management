using System.Threading.Tasks;

namespace gerenciador_projetos.Services
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(string to, string toName, string subject, string plainTextContent, string htmlContent);
    }
}
