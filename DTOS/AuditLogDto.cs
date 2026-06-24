namespace gerenciador_projetos.DTOs;

public class AuditLogDto
{
    public int Id { get; set; }
    public int ProjetoId { get; set; }
    public string ProjetoNome { get; set; }
    public string Acao { get; set; }
    public string? Usuario { get; set; }
    public DateTime DataHora { get; set; }
    public Dictionary<string, object?>? DadosAntigos { get; set; }
    public Dictionary<string, object?>? DadosNovos { get; set; }
    public List<string>? CamposAlterados { get; set; }
}
