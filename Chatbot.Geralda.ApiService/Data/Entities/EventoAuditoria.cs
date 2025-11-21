using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chatbot.Geralda.ApiService.Data.Entities;

/// <summary>
/// Representa um evento de auditoria do sistema (LGPD compliance).
/// Registra todas as operações críticas para rastreabilidade completa.
/// </summary>
[Table("eventos_auditoria", Schema = "mcp_intellicare")]
public class EventoAuditoria
{
    /// <summary>
    /// Identificador único do evento.
    /// </summary>
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// ID da jornada associada (se aplicável).
    /// </summary>
    [Column("jornada_id")]
    public Guid? JornadaId { get; set; }

    /// <summary>
    /// Identificador do usuário que executou a ação.
    /// </summary>
    [MaxLength(50)]
    [Column("usuario_id")]
    public string? UsuarioId { get; set; }

    /// <summary>
    /// Tipo do evento (ex: JORNADA_CRIADA, CONTEXTO_TRANSICAO, MENSAGEM_ENVIADA).
    /// </summary>
    [Required]
    [MaxLength(50)]
    [Column("tipo_evento")]
    public string TipoEvento { get; set; } = string.Empty;

    /// <summary>
    /// Tipo da entidade afetada (jornada, contexto, mensagem, etc).
    /// </summary>
    [MaxLength(50)]
    [Column("entidade_tipo")]
    public string? EntidadeTipo { get; set; }

    /// <summary>
    /// ID da entidade afetada.
    /// </summary>
    [Column("entidade_id")]
    public Guid? EntidadeId { get; set; }

    /// <summary>
    /// Estado da entidade antes da operação (snapshot JSON).
    /// </summary>
    [Column("dados_antes", TypeName = "jsonb")]
    public string? DadosAntes { get; set; }

    /// <summary>
    /// Estado da entidade após a operação (snapshot JSON).
    /// </summary>
    [Column("dados_depois", TypeName = "jsonb")]
    public string? DadosDepois { get; set; }

    /// <summary>
    /// Data/hora do evento.
    /// </summary>
    [Required]
    [Column("timestamp")]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Endereço IP de origem da requisição.
    /// </summary>
    [MaxLength(45)]
    [Column("ip_origem")]
    public string? IpOrigem { get; set; }

    // Navegação
    [ForeignKey(nameof(JornadaId))]
    public JornadaEc? Jornada { get; set; }
}

/// <summary>
/// Tipos de eventos de auditoria.
/// </summary>
public static class TipoEventoAuditoria
{
    // Eventos de Jornada
    public const string JornadaCriada = "JORNADA_CRIADA";
    public const string JornadaAtualizada = "JORNADA_ATUALIZADA";
    public const string JornadaConcluida = "JORNADA_CONCLUIDA";
    public const string JornadaCancelada = "JORNADA_CANCELADA";

    // Eventos de Contexto
    public const string ContextoIniciado = "CONTEXTO_INICIADO";
    public const string ContextoTransicao = "CONTEXTO_TRANSICAO";
    public const string ContextoConcluido = "CONTEXTO_CONCLUIDO";
    public const string ContextoCancelado = "CONTEXTO_CANCELADO";

    // Eventos de Mensagem
    public const string MensagemEnviada = "MENSAGEM_ENVIADA";
    public const string MensagemRecebida = "MENSAGEM_RECEBIDA";
    public const string MensagemEntregue = "MENSAGEM_ENTREGUE";
    public const string MensagemLida = "MENSAGEM_LIDA";
    public const string MensagemFalha = "MENSAGEM_FALHA";

    // Eventos de Conversação
    public const string ConversacaoIniciada = "CONVERSACAO_INICIADA";
    public const string ConversacaoEncerrada = "CONVERSACAO_ENCERRADA";

    // Eventos de Handoff
    public const string HandoffSolicitado = "HANDOFF_SOLICITADO";
    public const string HandoffAtendido = "HANDOFF_ATENDIDO";
    public const string HandoffConcluido = "HANDOFF_CONCLUIDO";

    // Eventos de Workflow
    public const string WorkflowIniciado = "WORKFLOW_INICIADO";
    public const string WorkflowConcluido = "WORKFLOW_CONCLUIDO";
    public const string WorkflowFalha = "WORKFLOW_FALHA";

    // Eventos de Sistema
    public const string ErroSistema = "ERRO_SISTEMA";
    public const string AlertaGerado = "ALERTA_GERADO";
}
