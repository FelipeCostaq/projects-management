using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using gerenciador_projetos.DTOs;
using gerenciador_projetos.Services;

namespace gerenciador_projetos.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjetosController : ControllerBase
{
    private readonly IProjetoService _projetoService;

    public ProjetosController(IProjetoService projetoService)
    {
        _projetoService = projetoService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProjetoDto>>> GetAll()
    {
        var projetos = await _projetoService.GetAllAsync();
        return Ok(projetos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProjetoDto>> GetById(int id)
    {
        var projeto = await _projetoService.GetByIdAsync(id);

        if (projeto == null)
            return NotFound(new { message = "Projeto não encontrado" });

        return Ok(projeto);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Editor")]
    public async Task<ActionResult<ProjetoDto>> Create([FromBody] CreateProjetoRequest request)
    {
        var projeto = await _projetoService.CreateAsync(request, User.Identity?.Name);
        return CreatedAtAction(nameof(GetById), new { id = projeto.Id }, projeto);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Editor")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProjetoRequest request)
    {
        try
        {
            var projeto = await _projetoService.UpdateAsync(id, request, User.Identity?.Name);
            return Ok(projeto);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "Projeto não encontrado" });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Editor")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _projetoService.DeleteAsync(id, User.Identity?.Name);
            return Ok(new { message = "Projeto deletado com sucesso" });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "Projeto não encontrado" });
        }
    }
}
