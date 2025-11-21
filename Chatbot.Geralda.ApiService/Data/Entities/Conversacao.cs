using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chatbot.Geralda.ApiService.Data.Entities;

/// <summary>
/// Representa uma conversação multicanal com o paciente/família.
/// </summary>
[Table("conversacoes", Schema = "mcp_intellicare")]
public class Conversacao
{
    /// <summary>
    /// Identificador único da conversação.
    /// </summary>
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// ID da jornada associada.
    /// </summary>
    [Required]
    [Column("jornada_id")]
    public Guid JornadaId { get; set; }

    /// <summary>
    /// Canal de comunicação: whatsapp, email, sms, rocket_chat.
    /// </summary>
    [Required]
    [MaxLength(20)]
    [Column("canal")]
    public string Canal { get; set; } = string.Empty;

    /// <summary>
    /// Identificador externo do canal (ex: número WhatsApp, email).
    /// </summary>
    [MaxLength(100)]
    [Column("canal_identificador")]
    public string? CanalIdentificador { get; set; }

    /// <summary>
    /// ID da sala no Rocket.Chat (se aplicável).
    /// </summary>
    [MaxLength(50)]
    [Column("rocket_chat_room_id")]
    public string? RocketChatRoomId { get; set; }

    /// <summary>
    /// Status da conversação: ATIVA, ENCERRADA.
    /// </summary>
    [Required]
    [MaxLength(20)]
    [Column("status")]
    public string Status { get; set; } = "ATIVA";

    /// <summary>
    /// Data/hora de criação da conversação.
    /// </summary>
    [Required]
    [Column("criada_em")]
    public DateTime CriadaEm { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Data/hora de encerramento da conversação.
    /// </summary>
    [Column("encerrada_em")]
    public DateTime? EncerradaEm { get; set; }

    // Navegação
    [ForeignKey(nameof(JornadaId))]
    public JornadaEc Jornada { get; set; } = null!;
    
    public ICollection<Mensagem> Mensagens { get; set; } = new List<Mensagem>();
}

/// <summary>
/// Canais de comunicação disponíveis.
/// </summary>
public static class CanalComunicacao
{
    public const string WhatsApp = "whatsapp";
    public const string Email = "email";
    public const string Sms = "sms";
    public const string RocketChat = "rocket_chat";
}

/// <summary>
/// Status possíveis de uma conversação.
/// </summary>
public static class ConversacaoStatus
{
    public const string Ativa = "ATIVA";
    public const string Encerrada = "ENCERRADA";
}
