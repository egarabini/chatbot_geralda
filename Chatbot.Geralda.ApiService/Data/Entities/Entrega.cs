using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chatbot.Geralda.ApiService.Data.Entities;

/// <summary>
/// Representa o rastreamento de entrega de uma mensagem no canal externo.
/// </summary>
[Table("entregas", Schema = "mcp_intellicare")]
public class Entrega
{
    /// <summary>
    /// Identificador único da entrega.
    /// </summary>
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// ID da mensagem associada.
    /// </summary>
    [Required]
    [Column("mensagem_id")]
    public Guid MensagemId { get; set; }

    /// <summary>
    /// ID externo da mensagem no canal (WhatsApp, Email, etc).
    /// </summary>
    [MaxLength(100)]
    [Column("canal_message_id")]
    public string? CanalMessageId { get; set; }

    /// <summary>
    /// Status da entrega: sent, delivered, read, failed.
    /// </summary>
    [Required]
    [MaxLength(20)]
    [Column("status")]
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Número da tentativa de envio.
    /// </summary>
    [Required]
    [Column("tentativa")]
    public int Tentativa { get; set; } = 1;

    /// <summary>
    /// Descrição do erro (se status = failed).
    /// </summary>
    [Column("erro_descricao")]
    public string? ErroDescricao { get; set; }

    /// <summary>
    /// Data/hora do evento de entrega.
    /// </summary>
    [Required]
    [Column("timestamp")]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    // Navegação
    [ForeignKey(nameof(MensagemId))]
    public Mensagem Mensagem { get; set; } = null!;
}

/// <summary>
/// Status de entrega de mensagem.
/// </summary>
public static class StatusEntrega
{
    /// <summary>
    /// Mensagem enviada para o canal.
    /// </summary>
    public const string Sent = "sent";

    /// <summary>
    /// Mensagem entregue no dispositivo do destinatário.
    /// </summary>
    public const string Delivered = "delivered";

    /// <summary>
    /// Mensagem lida pelo destinatário.
    /// </summary>
    public const string Read = "read";

    /// <summary>
    /// Falha no envio/entrega.
    /// </summary>
    public const string Failed = "failed";
}
