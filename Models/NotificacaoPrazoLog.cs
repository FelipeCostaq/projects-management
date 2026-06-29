using System;

namespace gerenciador_projetos.Models;

public class NotificacaoPrazoLog
{
    public int Id { get; set; }
    public int ProjetoId { get; set; }
    public string TipoPrazo { get; set; } = string.Empty; // "Documentacao", "Contestacao", "Resposta"
    public DateTime DataPrazoNotificada { get; set; }
    public DateTime DataEnvio { get; set; }

    public Projeto? Projeto { get; set; }
}
