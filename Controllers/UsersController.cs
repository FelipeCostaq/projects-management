using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using gerenciador_projetos.DTOs;
using gerenciador_projetos.Services;

namespace gerenciador_projetos.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ILogger<UsersController> _logger;
    private readonly IEmailService _emailService;

    public UsersController(
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ILogger<UsersController> logger,
        IEmailService emailService)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _logger = logger;
        _emailService = emailService;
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
            return BadRequest(new { message = "Um usuário com este e-mail já está cadastrado. Caso queira reenviar o convite, remova ele e convide novamente." });

        var generatedPassword = GenerateRandomPassword();
        var user = new IdentityUser { UserName = request.Email, Email = request.Email };
        var result = await _userManager.CreateAsync(user, generatedPassword);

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

        var emailContent = $@"
            <h2>Bem-vindo ao Gerenciador de Agendas!</h2>
            <p>Sua conta foi criada com sucesso.</p>
            <p><strong>E-mail:</strong> {request.Email}</p>
            <p><strong>Senha temporária:</strong> {generatedPassword}</p>
            <p>Recomendamos que você altere esta senha após o primeiro login.</p>
        ";

        await _emailService.SendEmailAsync(
            request.Email,
            "",
            "Sua conta foi criada - Gerenciador de Projetos",
            $"E-mail: {request.Email}\nSenha temporária: {generatedPassword}",
            emailContent
        );

        _logger.LogInformation($"Usuário {request.Email} cadastrado com sucesso pelo administrador na role {request.Role}. Email enviado com a senha temporária.");

        return CreatedAtAction(
            nameof(GetAll),
            new { },
            new
            {
                message = "Usuário criado com sucesso! Foi enviado o e-mail com a senha temporária.",
                userId = user.Id,
                email = user.Email,
                role = request.Role
            });
    }

    private static string GenerateRandomPassword(int length = 12)
    {
        const string uppers = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        const string lowers = "abcdefghijklmnopqrstuvwxyz";
        const string digits = "0123456789";
        const string nonAlphas = "!@#$%^&*";
        const string allChars = uppers + lowers + digits + nonAlphas;

        var random = Random.Shared;
        var password = new char[length];

        // Garante pelo menos um caractere de cada regra padrão do Identity
        password[0] = uppers[random.Next(uppers.Length)];
        password[1] = lowers[random.Next(lowers.Length)];
        password[2] = digits[random.Next(digits.Length)];
        password[3] = nonAlphas[random.Next(nonAlphas.Length)];

        for (int i = 4; i < length; i++)
        {
            password[i] = allChars[random.Next(allChars.Length)];
        }

        // Embaralha os caracteres para evitar um padrão fixo nos primeiros caracteres
        return new string(password.OrderBy(_ => random.Next()).ToArray());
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
