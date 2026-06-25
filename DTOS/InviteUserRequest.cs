using System.ComponentModel.DataAnnotations;

namespace gerenciador_projetos.DTOs;

public class InviteUserRequest
{
    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    public required string Email { get; set; }

    [Required(ErrorMessage = "A Role é obrigatória.")]
    public required string Role { get; set; } // "Admin", "Editor" ou "Visualizador"

    [Required(ErrorMessage = "A senha é obrigatória.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres.")]
    public required string Password { get; set; }
}
