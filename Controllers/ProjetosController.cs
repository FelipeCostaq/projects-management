using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using gerenciador_projetos.Data;
using gerenciador_projetos.Models;

namespace gerenciador_projetos.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjetosController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ProjetosController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProjetoDto>>> GetAll()
    {
        var projetos = await _context.Projetos
            .OrderByDescending(p => p.Data)
            .Select(p => MapToDto(p))
            .ToListAsync();

        return Ok(projetos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProjetoDto>> GetById(int id)
    {
        var projeto = await _context.Projetos.FindAsync(id);

        if (projeto == null)
            return NotFound(new { message = "Projeto não encontrado" });

        return Ok(MapToDto(projeto));
    }

    [HttpPost]
    [Authorize(Roles = "Editor")]
    public async Task<ActionResult<ProjetoDto>> Create([FromBody] CreateProjetoRequest request)
    {
        var projeto = new Projeto
        {
            Data = request.Data,
            Cliente = request.Cliente,
            Objeto = request.Objeto,
            Codigo = request.Codigo,
            LinkProjeto = request.LinkProjeto,
            Valor = request.Valor,
            Prazo = request.Prazo,
            Potencial = request.Potencial,
            Aderente = request.Aderente,
            Cidade = request.Cidade,
            UF = request.UF,
            Fonte = request.Fonte,
            Ganhamos = request.Ganhamos,
            PrazoDocumentacao = request.PrazoDocumentacao,
            PrazoContestacao = request.PrazoContestacao,
            PrazoResposta = request.PrazoResposta,
            DataAssinatura = request.DataAssinatura,
            Observacoes = request.Observacoes,
            CriadoEm = DateTime.UtcNow,
            CriadoPor = User.Identity?.Name
        };

        _context.Projetos.Add(projeto);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = projeto.Id }, MapToDto(projeto));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Editor")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProjetoRequest request)
    {
        var projeto = await _context.Projetos.FindAsync(id);

        if (projeto == null)
            return NotFound(new { message = "Projeto não encontrado" });

        projeto.Data = request.Data;
        projeto.Cliente = request.Cliente;
        projeto.Objeto = request.Objeto;
        projeto.Codigo = request.Codigo;
        projeto.LinkProjeto = request.LinkProjeto;
        projeto.Valor = request.Valor;
        projeto.Prazo = request.Prazo;
        projeto.Potencial = request.Potencial;
        projeto.Aderente = request.Aderente;
        projeto.Cidade = request.Cidade;
        projeto.UF = request.UF;
        projeto.Fonte = request.Fonte;
        projeto.Ganhamos = request.Ganhamos;
        projeto.PrazoDocumentacao = request.PrazoDocumentacao;
        projeto.PrazoContestacao = request.PrazoContestacao;
        projeto.PrazoResposta = request.PrazoResposta;
        projeto.DataAssinatura = request.DataAssinatura;
        projeto.Observacoes = request.Observacoes;
        projeto.AtualizadoEm = DateTime.UtcNow;
        projeto.AtualizadoPor = User.Identity?.Name;

        _context.Projetos.Update(projeto);
        await _context.SaveChangesAsync();

        return Ok(MapToDto(projeto));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Editor")]
    public async Task<IActionResult> Delete(int id)
    {
        var projeto = await _context.Projetos.FindAsync(id);

        if (projeto == null)
            return NotFound(new { message = "Projeto não encontrado" });

        _context.Projetos.Remove(projeto);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Projeto deletado com sucesso" });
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
}

public class ProjetoDto
{
    public int Id { get; set; }
    public DateTime Data { get; set; }
    public string Cliente { get; set; }
    public string Objeto { get; set; }
    public string Codigo { get; set; }
    public string? LinkProjeto { get; set; }
    public decimal Valor { get; set; }
    public DateTime Prazo { get; set; }
    public string? Potencial { get; set; }
    public bool Aderente { get; set; }
    public string Cidade { get; set; }
    public string UF { get; set; }
    public string Fonte { get; set; }
    public bool Ganhamos { get; set; }
    public DateTime PrazoDocumentacao { get; set; }
    public DateTime PrazoContestacao { get; set; }
    public DateTime PrazoResposta { get; set; }
    public DateTime DataAssinatura { get; set; }
    public string? Observacoes { get; set; }
    public DateTime CriadoEm { get; set; }
    public string? CriadoPor { get; set; }
    public DateTime AtualizadoEm { get; set; }
    public string? AtualizadoPor { get; set; }
}

public class CreateProjetoRequest
{
    public DateTime Data { get; set; }
    public required string Cliente { get; set; }
    public required string Objeto { get; set; }
    public required string Codigo { get; set; }
    public string? LinkProjeto { get; set; }
    public decimal Valor { get; set; }
    public DateTime Prazo { get; set; }
    public string? Potencial { get; set; }
    public bool Aderente { get; set; }
    public required string Cidade { get; set; }
    public required string UF { get; set; }
    public required string Fonte { get; set; }
    public bool Ganhamos { get; set; }
    public DateTime PrazoDocumentacao { get; set; }
    public DateTime PrazoContestacao { get; set; }
    public DateTime PrazoResposta { get; set; }
    public DateTime DataAssinatura { get; set; }
    public string? Observacoes { get; set; }
}

public class UpdateProjetoRequest
{
    public DateTime Data { get; set; }
    public required string Cliente { get; set; }
    public required string Objeto { get; set; }
    public required string Codigo { get; set; }
    public string? LinkProjeto { get; set; }
    public decimal Valor { get; set; }
    public DateTime Prazo { get; set; }
    public string? Potencial { get; set; }
    public bool Aderente { get; set; }
    public required string Cidade { get; set; }
    public required string UF { get; set; }
    public required string Fonte { get; set; }
    public bool Ganhamos { get; set; }
    public DateTime PrazoDocumentacao { get; set; }
    public DateTime PrazoContestacao { get; set; }
    public DateTime PrazoResposta { get; set; }
    public DateTime DataAssinatura { get; set; }
    public string? Observacoes { get; set; }
}
