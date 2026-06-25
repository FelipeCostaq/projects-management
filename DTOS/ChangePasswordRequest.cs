using System.ComponentModel.DataAnnotations;

namespace gerenciador_projetos.DTOs;

public class ChangePasswordRequest
{
    [Required(ErrorMessage = "A senha atual é obrigatória.")]
    public required string CurrentPassword { get; set; }

    [Required(ErrorMessage = "A nova senha é obrigatória.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A nova senha deve ter pelo menos 6 caracteres.")]
    public required string NewPassword { get; set; }
}
