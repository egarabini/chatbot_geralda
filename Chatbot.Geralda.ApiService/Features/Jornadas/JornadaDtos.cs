using System.ComponentModel.DataAnnotations;

namespace Chatbot.Geralda.ApiService.Features.Jornadas;

/// <summary>
/// DTO para criação de uma nova jornada.
/// </summary>
public class CriarJornadaRequest
{
    /// <summary>
    /// Identificador do paciente no sistema.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string PacienteId { get; set; } = string.Empty;

    /// <summary>
    /// Nome completo do paciente.
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string PacienteNome { get; set; } = string.Empty;

    /// <summary>
    /// Telefone WhatsApp para contato (+55DDXXXXXXXXX).
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string TelefoneWhatsapp { get; set; } = string.Empty;

    /// <summary>
    /// Data e hora da alta hospitalar.
    /// </summary>
    [Required]
    public DateTime DataAlta { get; set; }

    /// <summary>
    /// Unidade de origem da alta (ex: "Unidade Coronária").
    /// </summary>
    [MaxLength(100)]
    public string? UnidadeOrigem { get; set; }
}

/// <summary>
/// DTO para resposta de jornada.
/// </summary>
public class JornadaDto
{
    /// <summary>
    /// Identificador único da jornada.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Identificador do paciente no sistema.
    /// </summary>
    public string PacienteId { get; set; } = string.Empty;

    /// <summary>
    /// Nome completo do paciente.
    /// </summary>
    public string PacienteNome { get; set; } = string.Empty;

    /// <summary>
    /// Telefone WhatsApp para contato.
    /// </summary>
    public string TelefoneWhatsapp { get; set; } = string.Empty;

    /// <summary>
    /// Data e hora da alta hospitalar.
    /// </summary>
    public DateTime DataAlta { get; set; }

    /// <summary>
    /// Unidade de origem da alta.
    /// </summary>
    public string? UnidadeOrigem { get; set; }

    /// <summary>
    /// Status da jornada: ATIVA, CONCLUIDA, CANCELADA.
    /// </summary>
    public string Status { get; set; } = "ATIVA";

    /// <summary>
    /// Data de criação do registro.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Data da última atualização do registro.
    /// </summary>
    public DateTime UpdatedAt { get; set; }
}

/// <summary>
/// DTO para resposta de contexto ativo.
/// </summary>
public class ContextoAtivoDto
{
    /// <summary>
    /// Identificador único do contexto.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// ID da jornada associada.
    /// </summary>
    public Guid JornadaId { get; set; }

    /// <summary>
    /// Código do contexto (C21, C22, C12, etc).
    /// </summary>
    public string ContextoCodigo { get; set; } = string.Empty;

    /// <summary>
    /// Status do contexto: ATIVO, CONCLUIDO, CANCELADO.
    /// </summary>
    public string Status { get; set; } = "ATIVO";

    /// <summary>
    /// Data/hora de início do contexto.
    /// </summary>
    public DateTime IniciadoEm { get; set; }

    /// <summary>
    /// Data/hora de conclusão do contexto.
    /// </summary>
    public DateTime? ConcluidoEm { get; set; }
}

/// <summary>
/// DTO para resposta de conversação.
/// </summary>
public class ConversacaoDto
{
    /// <summary>
    /// Identificador único da conversação.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// ID da jornada associada.
    /// </summary>
    public Guid JornadaId { get; set; }

    /// <summary>
    /// Canal de comunicação.
    /// </summary>
    public string Canal { get; set; } = string.Empty;

    /// <summary>
    /// Identificador externo do canal.
    /// </summary>
    public string? CanalIdentificador { get; set; }

    /// <summary>
    /// Status da conversação.
    /// </summary>
    public string Status { get; set; } = "ATIVA";

    /// <summary>
    /// Data/hora de criação da conversação.
    /// </summary>
    public DateTime CriadaEm { get; set; }
}

/// <summary>
/// DTO para resposta de mensagem.
/// </summary>
public class MensagemDto
{
    /// <summary>
    /// Identificador único da mensagem.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// ID da conversação associada.
    /// </summary>
    public Guid ConversacaoId { get; set; }

    /// <summary>
    /// ID do contexto ativo quando a mensagem foi enviada.
    /// </summary>
    public Guid? ContextoId { get; set; }

    /// <summary>
    /// Direção da mensagem: inbound, outbound.
    /// </summary>
    public string Direcao { get; set; } = string.Empty;

    /// <summary>
    /// Conteúdo da mensagem.
    /// </summary>
    public string Conteudo { get; set; } = string.Empty;

    /// <summary>
    /// Tipo de conteúdo.
    /// </summary>
    public string TipoConteudo { get; set; } = "text";

    /// <summary>
    /// Data/hora de envio da mensagem.
    /// </summary>
    public DateTime EnviadaEm { get; set; }

    /// <summary>
    /// Data/hora de entrega da mensagem.
    /// </summary>
    public DateTime? EntregueEm { get; set; }

    /// <summary>
    /// Data/hora de leitura da mensagem.
    /// </summary>
    public DateTime? LidaEm { get; set; }
}
