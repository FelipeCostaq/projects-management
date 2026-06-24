namespace gerenciador_projetos.Models;

public class AuditLog
{
    public int Id { get; set; }
    public int ProjetoId { get; set; }
    public string Acao { get; set; }
    public string? Usuario { get; set; }
    public DateTime DataHora { get; set; }
    public string? DadosAntigos { get; set; } 
    public string? DadosNovos { get; set; } 
    public string? CamposAlterados { get; set; } 
}
