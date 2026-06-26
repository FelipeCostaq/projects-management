using System.ComponentModel.DataAnnotations;

namespace gerenciador_projetos.DTOs;

public class InviteUserRequest
{
    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    public required string Email { get; set; }

    [Required(ErrorMessage = "A Role é obrigatória.")]
    public required string Role { get; set; } // "Admin", "Editor" ou "Visualizador"
}
