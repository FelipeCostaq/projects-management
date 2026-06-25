namespace gerenciador_projetos.DTOs;

public class UserDto
{
    public required string Id { get; set; }
    public required string Email { get; set; }
    public required List<string> Roles { get; set; }
}
