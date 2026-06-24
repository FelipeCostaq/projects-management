using gerenciador_projetos.DTOs;
using gerenciador_projetos.Models;

namespace gerenciador_projetos.Services;

public interface IProjetoService
{
    Task<IEnumerable<ProjetoDto>> GetAllAsync();
    Task<ProjetoDto?> GetByIdAsync(int id);
    Task<ProjetoDto> CreateAsync(CreateProjetoRequest request, string? userName);
    Task<ProjetoDto> UpdateAsync(int id, UpdateProjetoRequest request, string? userName);
    Task DeleteAsync(int id, string? userName = null);
}
