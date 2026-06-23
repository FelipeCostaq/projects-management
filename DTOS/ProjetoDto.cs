namespace gerenciador_projetos.DTOs;

public class ProjetoDto
{
    public int Id { get; set; }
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
    public DateTime CriadoEm { get; set; }
    public string? CriadoPor { get; set; }
    public DateTime AtualizadoEm { get; set; }
    public string? AtualizadoPor { get; set; }
}
