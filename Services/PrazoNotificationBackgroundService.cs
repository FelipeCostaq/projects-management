using System;

using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TimeZoneConverter;
using gerenciador_projetos.Data;
using gerenciador_projetos.Models;

namespace gerenciador_projetos.Services;

public class PrazoNotificationBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<PrazoNotificationBackgroundService> _logger;

    public PrazoNotificationBackgroundService(
        IServiceProvider serviceProvider,
        ILogger<PrazoNotificationBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("[PrazoNotification] Serviço de notificação de prazos iniciado.");

        // Executa uma verificação inicial na inicialização
        await CheckAndSendNotificationsAsync(stoppingToken);

        // Timer periódico rodando a cada 1 minuto
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));

        while (!stoppingToken.IsCancellationRequested && await timer.WaitForNextTickAsync(stoppingToken))
        {
            await CheckAndSendNotificationsAsync(stoppingToken);
        }
    }

    private async Task CheckAndSendNotificationsAsync(CancellationToken stoppingToken)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

            var brasilZone = TZConvert.GetTimeZoneInfo("America/Sao_Paulo");
            var agoraBrasil = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, brasilZone);

            var projetos = await dbContext.Projetos
                .Where(p => !p.IsDeleted)
                .ToListAsync(stoppingToken);

            if (!projetos.Any())
                return;

            var usuarios = await dbContext.Users
                .Where(u => !string.IsNullOrEmpty(u.Email))
                .Select(u => new { u.Email, u.UserName })
                .ToListAsync(stoppingToken);

            if (!usuarios.Any())
                return;

            foreach (var projeto in projetos)
            {
                await ProcessarPrazoAsync(projeto, "Prazo", projeto.Prazo, agoraBrasil, dbContext, emailService, usuarios, stoppingToken);
                await ProcessarPrazoAsync(projeto, "Prazo de Documentação", projeto.PrazoDocumentacao, agoraBrasil, dbContext, emailService, usuarios, stoppingToken);
                await ProcessarPrazoAsync(projeto, "Prazo de Contestação", projeto.PrazoContestacao, agoraBrasil, dbContext, emailService, usuarios, stoppingToken);
                await ProcessarPrazoAsync(projeto, "Prazo de Resposta", projeto.PrazoResposta, agoraBrasil, dbContext, emailService, usuarios, stoppingToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[PrazoNotification] Erro ao verificar e enviar notificações de prazo.");
        }
    }

    private async Task ProcessarPrazoAsync(
        Projeto projeto,
        string tipoPrazo,
        DateTime dataPrazo,
        DateTime agoraBrasil,
        ApplicationDbContext dbContext,
        IEmailService emailService,
        IEnumerable<dynamic> usuarios,
        CancellationToken stoppingToken)
    {
        // Se o prazo não foi preenchido / padrão DateTime.MinValue, ignora
        if (dataPrazo == DateTime.MinValue)
            return;

        // Janela de alarme: 1 hora antes do prazo até o momento exato do prazo
        var inicioJanela = dataPrazo.AddHours(-1);

        if (agoraBrasil >= inicioJanela && agoraBrasil < dataPrazo)
        {
            // Verifica se já notificados para esta mesma data de prazo
            var jaNotificado = await dbContext.NotificacaoPrazoLogs
                .AnyAsync(n => n.ProjetoId == projeto.Id 
                            && n.TipoPrazo == tipoPrazo 
                            && n.DataPrazoNotificada == dataPrazo, stoppingToken);

            if (jaNotificado)
                return;

            _logger.LogInformation($"[PrazoNotification] Disparando alerta de 1h para {tipoPrazo} do Projeto ID {projeto.Id} (Código: {projeto.Codigo})");

            var subject = $"🚨 ALERTA DE PRAZO: {tipoPrazo.ToUpper()} em 1 hora! - Projeto {projeto.Codigo}";
            var htmlBody = GerarHtmlBody(projeto, tipoPrazo, dataPrazo);
            var plainText = $"ALERTA DE PRAZO: {tipoPrazo} vence em 1 hora ({dataPrazo:dd/MM/yyyy HH:mm}). Projeto: {projeto.Codigo} - {projeto.Cliente}.";

            foreach (var u in usuarios)
            {
                string email = u.Email;
                string nome = u.UserName ?? "Usuário";

                await emailService.SendEmailAsync(email, nome, subject, plainText, htmlBody);
            }

            // Registra o log no banco para não re-enviar
            var log = new NotificacaoPrazoLog
            {
                ProjetoId = projeto.Id,
                TipoPrazo = tipoPrazo,
                DataPrazoNotificada = dataPrazo,
                DataEnvio = agoraBrasil
            };

            dbContext.NotificacaoPrazoLogs.Add(log);
            await dbContext.SaveChangesAsync(stoppingToken);
        }
    }

    private static string GerarHtmlBody(Projeto projeto, string tipoPrazo, DateTime dataPrazo)
    {
        var ptBr = new CultureInfo("pt-BR");
        var valorFormatado = projeto.Valor.ToString("C", ptBr);
        var dataPrazoFormatada = dataPrazo.ToString("dd/MM/yyyy 'às' HH:mm", ptBr);

        return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{ font-family: Arial, sans-serif; background-color: #f4f6f9; margin: 0; padding: 20px; color: #333; }}
        .container {{ max-width: 600px; background: #ffffff; margin: 0 auto; border-radius: 8px; overflow: hidden; box-shadow: 0 4px 12px rgba(0,0,0,0.1); }}
        .header {{ background-color: #d9534f; color: #ffffff; padding: 20px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 20px; text-transform: uppercase; letter-spacing: 1px; }}
        .content {{ padding: 25px; }}
        .alert-box {{ background-color: #fdf7f7; border-left: 4px solid #d9534f; padding: 15px; margin-bottom: 20px; border-radius: 4px; }}
        .alert-title {{ font-weight: bold; color: #d9534f; font-size: 16px; margin-bottom: 5px; }}
        .info-table {{ width: 100%; border-collapse: collapse; margin-top: 15px; }}
        .info-table td {{ padding: 10px; border-bottom: 1px solid #eee; }}
        .info-table tr:last-child td {{ border-bottom: none; }}
        .label {{ font-weight: bold; color: #555; width: 35%; }}
        .value {{ color: #222; }}
        .btn-link {{ display: inline-block; background-color: #0275d8; color: #ffffff; text-decoration: none; padding: 10px 18px; border-radius: 4px; font-weight: bold; margin-top: 15px; }}
        .footer {{ background-color: #f8f9fa; text-align: center; padding: 15px; font-size: 12px; color: #777; border-top: 1px solid #eee; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🚨 Alerta de Prazo Próximo</h1>
        </div>
        <div class='content'>
            <div class='alert-box'>
                <div class='alert-title'>Atenção: {tipoPrazo} vence em 1 hora!</div>
                <div><strong>Vencimento:</strong> {dataPrazoFormatada} (Horário de Brasília)</div>
            </div>

            <h3>Informações do Projeto</h3>
            <table class='info-table'>
                <tr>
                    <td class='label'>Código:</td>
                    <td class='value'><strong>{projeto.Codigo}</strong></td>
                </tr>
                <tr>
                    <td class='label'>Cliente:</td>
                    <td class='value'>{projeto.Cliente}</td>
                </tr>
                <tr>
                    <td class='label'>Objeto:</td>
                    <td class='value'>{projeto.Objeto}</td>
                </tr>
                <tr>
                    <td class='label'>Valor:</td>
                    <td class='value'>{valorFormatado}</td>
                </tr>
                <tr>
                    <td class='label'>Localidade:</td>
                    <td class='value'>{projeto.Cidade} / {projeto.UF}</td>
                </tr>
                {(string.IsNullOrEmpty(projeto.Observacoes) ? "" : $@"
                <tr>
                    <td class='label'>Observações:</td>
                    <td class='value'>{projeto.Observacoes}</td>
                </tr>")}
            </table>

            {(string.IsNullOrEmpty(projeto.LinkProjeto) ? "" : $@"
            <div style='text-align: center;'>
                <a href='{projeto.LinkProjeto}' target='_blank' class='btn-link'>Acessar Link do Projeto</a>
            </div>")}
        </div>
        <div class='footer'>
            Este é um e-mail automático gerado pelo sistema de Gestão de Agendas TIMEWARE.
        </div>
    </div>
</body>
</html>";
    }
}
