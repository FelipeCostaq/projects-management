using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using gerenciador_projetos.Data;
using gerenciador_projetos.DTOs;
using gerenciador_projetos.Models;
using TimeZoneConverter;

namespace gerenciador_projetos.Services;

public class AuditService : IAuditService
{
    private readonly ApplicationDbContext _context;

    public AuditService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AuditLogDto>> GetAllAsync()
    {
        var logs = await _context.AuditLogs
            .OrderByDescending(a => a.DataHora)
            .ToListAsync();

        return logs.Select(log => MapToDto(log)).ToList();
    }

    public async Task RecordCreationAsync(int projetoId, ProjetoDto projeto, string? usuario)
    {
        var projeto_db = await _context.Projetos.FindAsync(projetoId);

        var dadosNovos = new Dictionary<string, object?>
        {
            { "Data", projeto.Data },
            { "Cliente", projeto.Cliente },
            { "Objeto", projeto.Objeto },
            { "Codigo", projeto.Codigo },
            { "Valor", projeto.Valor },
            { "Prazo", projeto.Prazo },
            { "Potencial", projeto.Potencial },
            { "Aderente", projeto.Aderente },
            { "Cidade", projeto.Cidade },
            { "UF", projeto.UF },
            { "Fonte", projeto.Fonte },
            { "Ganhamos", projeto.Ganhamos },
            { "LinkProjeto", projeto.LinkProjeto },
            { "PrazoDocumentacao", projeto.PrazoDocumentacao },
            { "PrazoContestacao", projeto.PrazoContestacao },
            { "PrazoResposta", projeto.PrazoResposta },
            { "DataAssinatura", projeto.DataAssinatura },
            { "Observacoes", projeto.Observacoes }
        };

        var auditLog = new AuditLog
        {
            ProjetoId = projetoId,
            Acao = "Criação",
            Usuario = usuario,
            DataHora = TruncateToMinutes(GetBrasilDateTime()),
            DadosNovos = JsonSerializer.Serialize(dadosNovos),
            CamposAlterados = JsonSerializer.Serialize(dadosNovos.Keys.ToList())
        };

        _context.AuditLogs.Add(auditLog);
        await _context.SaveChangesAsync();
    }

    public async Task RecordUpdateAsync(int projetoId, ProjetoDto dadosAntigos, ProjetoDto dadosNovos, string? usuario)
    {
        var camposAlterados = new List<string>();
        var oldData = new Dictionary<string, object?>();
        var newData = new Dictionary<string, object?>();

        var campos = new[]
        {
            ("Data", (object?)dadosAntigos.Data, (object?)dadosNovos.Data),
            ("Cliente", (object?)dadosAntigos.Cliente, (object?)dadosNovos.Cliente),
            ("Objeto", (object?)dadosAntigos.Objeto, (object?)dadosNovos.Objeto),
            ("Codigo", (object?)dadosAntigos.Codigo, (object?)dadosNovos.Codigo),
            ("Valor", (object?)dadosAntigos.Valor, (object?)dadosNovos.Valor),
            ("Prazo", (object?)dadosAntigos.Prazo, (object?)dadosNovos.Prazo),
            ("Potencial", (object?)dadosAntigos.Potencial, (object?)dadosNovos.Potencial),
            ("Aderente", (object?)dadosAntigos.Aderente, (object?)dadosNovos.Aderente),
            ("Cidade", (object?)dadosAntigos.Cidade, (object?)dadosNovos.Cidade),
            ("UF", (object?)dadosAntigos.UF, (object?)dadosNovos.UF),
            ("Fonte", (object?)dadosAntigos.Fonte, (object?)dadosNovos.Fonte),
            ("Ganhamos", (object?)dadosAntigos.Ganhamos, (object?)dadosNovos.Ganhamos),
            ("LinkProjeto", (object?)dadosAntigos.LinkProjeto, (object?)dadosNovos.LinkProjeto),
            ("PrazoDocumentacao", (object?)dadosAntigos.PrazoDocumentacao, (object?)dadosNovos.PrazoDocumentacao),
            ("PrazoContestacao", (object?)dadosAntigos.PrazoContestacao, (object?)dadosNovos.PrazoContestacao),
            ("PrazoResposta", (object?)dadosAntigos.PrazoResposta, (object?)dadosNovos.PrazoResposta),
            ("DataAssinatura", (object?)dadosAntigos.DataAssinatura, (object?)dadosNovos.DataAssinatura),
            ("Observacoes", (object?)dadosAntigos.Observacoes, (object?)dadosNovos.Observacoes)
        };

        foreach (var (campo, oldValue, newValue) in campos)
        {
            bool isDifferent = false;

            if (oldValue == null && newValue == null)
            {
                isDifferent = false;
            }
            else if (oldValue == null || newValue == null)
            {
                isDifferent = true;
            }
            else
            {
                isDifferent = !Equals(oldValue, newValue);
            }

            if (isDifferent)
            {
                camposAlterados.Add(campo);
                oldData[campo] = oldValue;
                newData[campo] = newValue;
            }
        }

        if (camposAlterados.Count == 0)
            return;

        var auditLog = new AuditLog
        {
            ProjetoId = projetoId,
            Acao = "Edição",
            Usuario = usuario,
            DataHora = TruncateToMinutes(GetBrasilDateTime()),
            DadosAntigos = JsonSerializer.Serialize(oldData),
            DadosNovos = JsonSerializer.Serialize(newData),
            CamposAlterados = JsonSerializer.Serialize(camposAlterados)
        };

        _context.AuditLogs.Add(auditLog);
        await _context.SaveChangesAsync();
    }

    public async Task RecordDeletionAsync(int projetoId, ProjetoDto projeto, string? usuario)
    {
        var dadosAntigos = new Dictionary<string, object?>
        {
            { "Data", projeto.Data },
            { "Cliente", projeto.Cliente },
            { "Objeto", projeto.Objeto },
            { "Codigo", projeto.Codigo },
            { "Valor", projeto.Valor },
            { "Prazo", projeto.Prazo },
            { "Potencial", projeto.Potencial },
            { "Aderente", projeto.Aderente },
            { "Cidade", projeto.Cidade },
            { "UF", projeto.UF },
            { "Fonte", projeto.Fonte },
            { "Ganhamos", projeto.Ganhamos },
            { "LinkProjeto", projeto.LinkProjeto },
            { "PrazoDocumentacao", projeto.PrazoDocumentacao },
            { "PrazoContestacao", projeto.PrazoContestacao },
            { "PrazoResposta", projeto.PrazoResposta },
            { "DataAssinatura", projeto.DataAssinatura },
            { "Observacoes", projeto.Observacoes }
        };

        var auditLog = new AuditLog
        {
            ProjetoId = projetoId,
            Acao = "Deleção",
            Usuario = usuario,
            DataHora = TruncateToMinutes(GetBrasilDateTime()),
            DadosAntigos = JsonSerializer.Serialize(dadosAntigos)
        };

        _context.AuditLogs.Add(auditLog);
        await _context.SaveChangesAsync();
    }

    private AuditLogDto MapToDto(AuditLog log)
    {
        var projeto = _context.Projetos.FirstOrDefault(p => p.Id == log.ProjetoId);

        var dadosAntigos = log.DadosAntigos != null
            ? JsonSerializer.Deserialize<Dictionary<string, object?>>(log.DadosAntigos)
            : null;

        var dadosNovos = log.DadosNovos != null
            ? JsonSerializer.Deserialize<Dictionary<string, object?>>(log.DadosNovos)
            : null;

        var camposAlterados = log.CamposAlterados != null
            ? JsonSerializer.Deserialize<List<string>>(log.CamposAlterados)
            : new List<string>();

        string projetoNome;
        if (projeto != null)
        {
            projetoNome = projeto.Cliente;
        }
        else if (dadosAntigos != null && dadosAntigos.TryGetValue("Cliente", out var cliente))
        {
            projetoNome = cliente?.ToString() ?? "Projeto Deletado";
        }
        else if (dadosNovos != null && dadosNovos.TryGetValue("Cliente", out var clienteNovo))
        {
            projetoNome = clienteNovo?.ToString() ?? "Projeto Deletado";
        }
        else
        {
            projetoNome = "Projeto Deletado";
        }

        return new AuditLogDto
        {
            Id = log.Id,
            ProjetoId = log.ProjetoId,
            ProjetoNome = projetoNome,
            Acao = log.Acao,
            Usuario = log.Usuario,
            DataHora = log.DataHora,
            DadosAntigos = dadosAntigos,
            DadosNovos = dadosNovos,
            CamposAlterados = camposAlterados
        };
    }

    private static DateTime TruncateToMinutes(DateTime dt) => new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, 0, dt.Kind);

    private static DateTime GetBrasilDateTime()
    {
        var brasilZone = TZConvert.GetTimeZoneInfo("America/Sao_Paulo");
        var brasilTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, brasilZone);

        return DateTime.SpecifyKind(brasilTime, DateTimeKind.Unspecified);
    }
}
