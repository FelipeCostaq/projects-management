using gerenciador_projetos.DTOs;

namespace gerenciador_projetos.Services;

public interface IAuditService
{
    Task<IEnumerable<AuditLogDto>> GetAllAsync();
    Task RecordCreationAsync(int projetoId, ProjetoDto projeto, string? usuario);
    Task RecordUpdateAsync(int projetoId, ProjetoDto dadosAntigos, ProjetoDto dadosNovos, string? usuario);
    Task RecordDeletionAsync(int projetoId, ProjetoDto projeto, string? usuario);
}
