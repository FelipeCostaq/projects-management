using Microsoft.EntityFrameworkCore;
using gerenciador_projetos.DTOs;
using gerenciador_projetos.Data;
using gerenciador_projetos.Models;
using TimeZoneConverter;

namespace gerenciador_projetos.Services;

public class ProjetoService : IProjetoService
{
    private readonly ApplicationDbContext _context;
    private readonly IAuditService _auditService;

    public ProjetoService(ApplicationDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    public async Task<IEnumerable<ProjetoDto>> GetAllAsync()
    {
        var projetos = await _context.Projetos
            .Where(p => !p.IsDeleted)
            .OrderByDescending(p => p.Data)
            .Select(p => MapToDto(p))
            .ToListAsync();

        return projetos;
    }

    public async Task<ProjetoDto?> GetByIdAsync(int id)
    {
        var projeto = await _context.Projetos.FindAsync(id);

        if (projeto == null || projeto.IsDeleted)
            return null;

        return MapToDto(projeto);
    }

    public async Task<ProjetoDto> CreateAsync(CreateProjetoRequest request, string? userName)
    {
        var projeto = new Projeto
        {
            Data = TruncateToMinutes(GetBrasilDateTime()),
            Cliente = request.Cliente,
            Objeto = request.Objeto,
            Codigo = request.Codigo,
            LinkProjeto = request.LinkProjeto,
            Valor = request.Valor,
            Prazo = TruncateToMinutes(request.Prazo),
            Potencial = request.Potencial,
            Aderente = request.Aderente,
            Cidade = request.Cidade,
            UF = request.UF,
            Fonte = request.Fonte,
            Ganhamos = request.Ganhamos,
            PrazoDocumentacao = TruncateToMinutes(request.PrazoDocumentacao),
            PrazoContestacao = TruncateToMinutes(request.PrazoContestacao),
            PrazoResposta = TruncateToMinutes(request.PrazoResposta),
            DataAssinatura = TruncateToMinutes(request.DataAssinatura),
            Observacoes = request.Observacoes,
            CriadoEm = DateTime.UtcNow,
            CriadoPor = userName
        };

        _context.Projetos.Add(projeto);
        await _context.SaveChangesAsync();

        var projetoDto = MapToDto(projeto);
        await _auditService.RecordCreationAsync(projeto.Id, projetoDto, userName);

        return projetoDto;
    }

    public async Task<ProjetoDto> UpdateAsync(int id, UpdateProjetoRequest request, string? userName)
    {
        var projeto = await _context.Projetos.FindAsync(id);

        if (projeto == null)
            throw new KeyNotFoundException($"Projeto com ID {id} não encontrado");

        var dadosAntigos = MapToDto(projeto);

        projeto.Cliente = request.Cliente;
        projeto.Objeto = request.Objeto;
        projeto.Codigo = request.Codigo;
        projeto.LinkProjeto = request.LinkProjeto;
        projeto.Valor = request.Valor;
        projeto.Prazo = TruncateToMinutes(request.Prazo);
        projeto.Potencial = request.Potencial;
        projeto.Aderente = request.Aderente;
        projeto.Cidade = request.Cidade;
        projeto.UF = request.UF;
        projeto.Fonte = request.Fonte;
        projeto.Ganhamos = request.Ganhamos;
        projeto.PrazoDocumentacao = TruncateToMinutes(request.PrazoDocumentacao);
        projeto.PrazoContestacao = TruncateToMinutes(request.PrazoContestacao);
        projeto.PrazoResposta = TruncateToMinutes(request.PrazoResposta);
        projeto.DataAssinatura = TruncateToMinutes(request.DataAssinatura);
        projeto.Observacoes = request.Observacoes;
        projeto.AtualizadoEm = DateTime.UtcNow;
        projeto.AtualizadoPor = userName;

        var dadosNovos = MapToDto(projeto);

        _context.Projetos.Update(projeto);
        await _context.SaveChangesAsync();

        await _auditService.RecordUpdateAsync(id, dadosAntigos, dadosNovos, userName);

        return MapToDto(projeto);
    }

    public async Task DeleteAsync(int id, string? userName = null)
    {
        var projeto = await _context.Projetos.FindAsync(id);

        if (projeto == null)
            throw new KeyNotFoundException($"Projeto com ID {id} não encontrado");

        var projetoDto = MapToDto(projeto);

        projeto.IsDeleted = true;
        projeto.DeletadoEm = DateTime.UtcNow;
        projeto.DeletadoPor = userName;

        _context.Projetos.Update(projeto);
        await _context.SaveChangesAsync();

        await _auditService.RecordDeletionAsync(id, projetoDto, userName);
    }

    private static ProjetoDto MapToDto(Projeto projeto)
    {
        return new ProjetoDto
        {
            Id = projeto.Id,
            Data = projeto.Data,
            Cliente = projeto.Cliente,
            Objeto = projeto.Objeto,
            Codigo = projeto.Codigo,
            LinkProjeto = projeto.LinkProjeto,
            Valor = projeto.Valor,
            Prazo = projeto.Prazo,
            Potencial = projeto.Potencial,
            Aderente = projeto.Aderente,
            Cidade = projeto.Cidade,
            UF = projeto.UF,
            Fonte = projeto.Fonte,
            Ganhamos = projeto.Ganhamos,
            PrazoDocumentacao = projeto.PrazoDocumentacao,
            PrazoContestacao = projeto.PrazoContestacao,
            PrazoResposta = projeto.PrazoResposta,
            DataAssinatura = projeto.DataAssinatura,
            Observacoes = projeto.Observacoes,
            CriadoEm = projeto.CriadoEm,
            CriadoPor = projeto.CriadoPor,
            AtualizadoEm = projeto.AtualizadoEm,
            AtualizadoPor = projeto.AtualizadoPor
        };
    }

    private static DateTime TruncateToMinutes(DateTime dt) => new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, 0, dt.Kind);

    private static DateTime GetBrasilDateTime()
    {
        var brasilZone = TZConvert.GetTimeZoneInfo("America/Sao_Paulo");
        return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, brasilZone);
    }
}
