using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chatbot.Geralda.ApiService.Data.Entities;

/// <summary>
/// Representa um contexto operacional da jornada (C21, C22, C12, etc).
/// Contextos modulam os protocolos e ações disponíveis.
/// </summary>
[Table("contextos_ativos", Schema = "mcp_intellicare")]
public class ContextoAtivo
{
    /// <summary>
    /// Identificador único do contexto.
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
    /// Código do contexto (C21, C22, C12, C99, etc).
    /// </summary>
    [Required]
    [MaxLength(10)]
    [Column("contexto_codigo")]
    public string ContextoCodigo { get; set; } = string.Empty;

    /// <summary>
    /// Status do contexto: ATIVO, CONCLUIDO, CANCELADO.
    /// </summary>
    [Required]
    [MaxLength(20)]
    [Column("status")]
    public string Status { get; set; } = "ATIVO";

    /// <summary>
    /// Dados específicos do contexto em formato JSON.
    /// </summary>
    [Column("dados", TypeName = "jsonb")]
    public string? Dados { get; set; }

    /// <summary>
    /// Data/hora de início do contexto.
    /// </summary>
    [Required]
    [Column("iniciado_em")]
    public DateTime IniciadoEm { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Data/hora de conclusão do contexto (null se ainda ativo).
    /// </summary>
    [Column("concluido_em")]
    public DateTime? ConcluidoEm { get; set; }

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
    [ForeignKey(nameof(JornadaId))]
    public JornadaEc Jornada { get; set; } = null!;
    
    public ICollection<Mensagem> Mensagens { get; set; } = new List<Mensagem>();
}

/// <summary>
/// Códigos de contexto disponíveis.
/// </summary>
public static class ContextoCodigo
{
    /// <summary>
    /// C21 - Boas-vindas inicial ao paciente/família.
    /// </summary>
    public const string BoasVindas = "C21";

    /// <summary>
    /// C22 - Notificação para Atenção Primária à Saúde (APS).
    /// </summary>
    public const string NotificacaoAPS = "C22";

    /// <summary>
    /// C12 - Handoff para agente humano (Gerenciador do Cuidado).
    /// </summary>
    public const string Handoff = "C12";

    /// <summary>
    /// C99 - Jornada encerrada.
    /// </summary>
    public const string Encerrado = "C99";

    /// <summary>
    /// C23 - Notificação de alta APS (futuro).
    /// </summary>
    public const string NotificacaoAltaAPS = "C23";

    /// <summary>
    /// C24 - Check-in pós-alta 24/48/72h (futuro).
    /// </summary>
    public const string CheckInPosAlta = "C24";

    /// <summary>
    /// C5 - Geração assistida de Plano de Cuidado (futuro).
    /// </summary>
    public const string PlanoCuidado = "C5";

    /// <summary>
    /// C20 - Briefing de plantão (futuro).
    /// </summary>
    public const string BriefingPlantao = "C20";
}

/// <summary>
/// Status possíveis de um contexto.
/// </summary>
public static class ContextoStatus
{
    public const string Ativo = "ATIVO";
    public const string Concluido = "CONCLUIDO";
    public const string Cancelado = "CANCELADO";
}
