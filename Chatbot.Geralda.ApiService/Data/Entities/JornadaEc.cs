using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chatbot.Geralda.ApiService.Data.Entities;

/// <summary>
/// Representa uma jornada de Coordenação da Transição do Cuidado pós-alta hospitalar (CTC-AH).
/// </summary>
[Table("jornadas_ec", Schema = "mcp_intellicare")]
public class JornadaEc
{
    /// <summary>
    /// Identificador único da jornada.
    /// </summary>
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Identificador do paciente no sistema.
    /// </summary>
    [Required]
    [MaxLength(50)]
    [Column("paciente_id")]
    public string PacienteId { get; set; } = string.Empty;

    /// <summary>
    /// Nome completo do paciente.
    /// </summary>
    [Required]
    [MaxLength(200)]
    [Column("paciente_nome")]
    public string PacienteNome { get; set; } = string.Empty;

    /// <summary>
    /// Telefone WhatsApp para contato (+55DDXXXXXXXXX).
    /// </summary>
    [Required]
    [MaxLength(20)]
    [Column("telefone_whatsapp")]
    public string TelefoneWhatsapp { get; set; } = string.Empty;

    /// <summary>
    /// Data e hora da alta hospitalar.
    /// </summary>
    [Required]
    [Column("data_alta")]
    public DateTime DataAlta { get; set; }

    /// <summary>
    /// Unidade de origem da alta (ex: "Unidade Coronária").
    /// </summary>
    [MaxLength(100)]
    [Column("unidade_origem")]
    public string? UnidadeOrigem { get; set; }

    /// <summary>
    /// Status da jornada: ATIVA, CONCLUIDA, CANCELADA.
    /// </summary>
    [Required]
    [MaxLength(20)]
    [Column("status")]
    public string Status { get; set; } = "ATIVA";

    /// <summary>
    /// Metadados adicionais em formato JSON.
    /// </summary>
    [Column("metadados", TypeName = "jsonb")]
    public string? Metadados { get; set; }

    /// <summary>
    /// Data de criação do registro.
    /// </summary>
    [Required]
    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Data da última atualização do registro.
    /// </summary>
    [Required]
    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navegação
    public ICollection<ContextoAtivo> Contextos { get; set; } = new List<ContextoAtivo>();
    public ICollection<Conversacao> Conversacoes { get; set; } = new List<Conversacao>();
    public ICollection<EventoAuditoria> EventosAuditoria { get; set; } = new List<EventoAuditoria>();
}

/// <summary>
/// Status possíveis de uma jornada.
/// </summary>
public static class JornadaStatus
{
    public const string Ativa = "ATIVA";
    public const string Concluida = "CONCLUIDA";
    public const string Cancelada = "CANCELADA";
}
