namespace gerenciador_projetos.Models;

public class Projeto
{
    public int Id { get; set; }

    public DateTime Data { get; set; }
    public string Cliente { get; set; } = string.Empty;
    public string Objeto { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public string? LinkProjeto { get; set; }

    public decimal Valor { get; set; }
    public DateTime Prazo { get; set; }

    public string? Potencial { get; set; } // Ex: "10 anos", "15 anos"

    public bool Aderente { get; set; }

    public string Cidade { get; set; } = string.Empty;
    public string UF { get; set; } = string.Empty;

    public string Fonte { get; set; } = string.Empty;

    public bool Ganhamos { get; set; }

    public DateTime PrazoDocumentacao { get; set; }
    public DateTime PrazoContestacao { get; set; }
    public DateTime PrazoResposta { get; set; }

    public DateTime DataAssinatura { get; set; }

    public string? Observacoes { get; set; }

    // Auditoria
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public string? CriadoPor { get; set; }
    public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;
    public string? AtualizadoPor { get; set; }

    // Soft Delete
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletadoEm { get; set; }
    public string? DeletadoPor { get; set; }
}
