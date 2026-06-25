using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using gerenciador_projetos.DTOs;

namespace gerenciador_projetos.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ILogger<UsersController> _logger;

    public UsersController(
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ILogger<UsersController> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
    {
        var users = await _userManager.Users.ToListAsync();
        var userDtos = new List<UserDto>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            userDtos.Add(new UserDto
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                Roles = roles.ToList()
            });
        }

        return Ok(userDtos);
    }

    [HttpPost("invite")]
    public async Task<IActionResult> Invite([FromBody] InviteUserRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var roleExists = await _roleManager.RoleExistsAsync(request.Role);
        if (!roleExists)
            return BadRequest(new { message = $"O papel '{request.Role}' não é válido. Escolha entre: Admin, Editor ou Visualizador." });

        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        
        if (existingUser != null)
            return BadRequest(new { message = "Um usuário com este e-mail já está cadastrado." });

        var user = new IdentityUser { UserName = request.Email, Email = request.Email };
        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description);
            return BadRequest(new { message = "Falha ao criar o usuário.", errors });
        }

        var roleResult = await _userManager.AddToRoleAsync(user, request.Role);
        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            var errors = roleResult.Errors.Select(e => e.Description);
            return BadRequest(new { message = "Falha ao atribuir permissões (role) ao usuário.", errors });
        }

        _logger.LogInformation($"Usuário {request.Email} cadastrado com sucesso pelo administrador na role {request.Role}.");

        return CreatedAtAction(
            nameof(GetAll),
            new { },
            new
            {
                message = "Usuário criado com sucesso!",
                userId = user.Id,
                email = user.Email,
                role = request.Role
            });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return NotFound(new { message = "Usuário não encontrado." });

        var loggedInUserEmail = User.Identity?.Name;
        if (user.Email == loggedInUserEmail)
            return BadRequest(new { message = "Você não pode excluir a sua própria conta de administrador." });

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
            return BadRequest(new { message = "Erro ao deletar usuário." });
        

        _logger.LogInformation($"Usuário {user.Email} removido com sucesso.");
        return Ok(new { message = "Usuário removido com sucesso." });
    }
}
