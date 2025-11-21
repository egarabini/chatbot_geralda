using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chatbot.Geralda.ApiService.Data.Entities;

/// <summary>
/// Representa uma mensagem enviada ou recebida em uma conversação.
/// Implementa journaling completo para auditoria e LGPD.
/// </summary>
[Table("mensagens", Schema = "mcp_intellicare")]
public class Mensagem
{
    /// <summary>
    /// Identificador único da mensagem.
    /// </summary>
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// ID da conversação associada.
    /// </summary>
    [Required]
    [Column("conversacao_id")]
    public Guid ConversacaoId { get; set; }

    /// <summary>
    /// ID do contexto ativo quando a mensagem foi enviada/recebida.
    /// </summary>
    [Column("contexto_id")]
    public Guid? ContextoId { get; set; }

    /// <summary>
    /// Direção da mensagem: inbound (recebida), outbound (enviada).
    /// </summary>
    [Required]
    [MaxLength(10)]
    [Column("direcao")]
    public string Direcao { get; set; } = string.Empty;

    /// <summary>
    /// Conteúdo da mensagem.
    /// </summary>
    [Required]
    [Column("conteudo")]
    public string Conteudo { get; set; } = string.Empty;

    /// <summary>
    /// Tipo de conteúdo: text, image, audio, document, location.
    /// </summary>
    [MaxLength(20)]
    [Column("tipo_conteudo")]
    public string TipoConteudo { get; set; } = "text";

    /// <summary>
    /// Metadados adicionais em formato JSON.
    /// </summary>
    [Column("metadados", TypeName = "jsonb")]
    public string? Metadados { get; set; }

    /// <summary>
    /// Data/hora de envio da mensagem.
    /// </summary>
    [Required]
    [Column("enviada_em")]
    public DateTime EnviadaEm { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Data/hora de entrega da mensagem (confirmação do canal).
    /// </summary>
    [Column("entregue_em")]
    public DateTime? EntregueEm { get; set; }

    /// <summary>
    /// Data/hora de leitura da mensagem (se disponível).
    /// </summary>
    [Column("lida_em")]
    public DateTime? LidaEm { get; set; }

    // Navegação
    [ForeignKey(nameof(ConversacaoId))]
    public Conversacao Conversacao { get; set; } = null!;

    [ForeignKey(nameof(ContextoId))]
    public ContextoAtivo? Contexto { get; set; }

    public ICollection<Entrega> Entregas { get; set; } = new List<Entrega>();
}

/// <summary>
/// Direção da mensagem.
/// </summary>
public static class DirecaoMensagem
{
    /// <summary>
    /// Mensagem recebida do paciente/família.
    /// </summary>
    public const string Inbound = "inbound";

    /// <summary>
    /// Mensagem enviada para o paciente/família.
    /// </summary>
    public const string Outbound = "outbound";
}

/// <summary>
/// Tipos de conteúdo de mensagem.
/// </summary>
public static class TipoConteudo
{
    public const string Text = "text";
    public const string Image = "image";
    public const string Audio = "audio";
    public const string Document = "document";
    public const string Location = "location";
}
