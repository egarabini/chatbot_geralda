using Chatbot.Geralda.Shared.Common;
using Chatbot.Geralda.Shared.Models;
using FluentResults;
using Npgsql;

namespace Chatbot.Geralda.ApiService.Features.Jornadas;

/// <summary>
/// Interface para o serviço de jornadas.
/// </summary>
public interface IJornadaService
{
    /// <summary>
    /// Cria uma nova jornada.
    /// </summary>
    Task<Result<ApiResponse<JornadaDto>>> CriarJornadaAsync(CriarJornadaRequest request);

    /// <summary>
    /// Busca uma jornada por ID.
    /// </summary>
    Task<Result<ApiResponse<JornadaDto>>> BuscarPorIdAsync(Guid id);

    /// <summary>
    /// Lista jornadas com paginação.
    /// </summary>
    Task<Result<ApiResponse<IEnumerable<JornadaDto>>>> ListarJornadasAsync(int pagina = 1, int tamanho = 10);

    /// <summary>
    /// Busca jornadas por paciente.
    /// </summary>
    Task<Result<ApiResponse<IEnumerable<JornadaDto>>>> BuscarPorPacienteAsync(string pacienteId);

    /// <summary>
    /// Busca contexto ativo de uma jornada.
    /// </summary>
    Task<Result<ApiResponse<ContextoAtivoDto>>> BuscarContextoAtivoAsync(Guid jornadaId);
}

/// <summary>
/// Implementação do serviço de jornadas usando Dapper.
/// </summary>
public class JornadaService : IJornadaService
{
    private readonly NpgsqlDataSource _dataSource;
    private readonly ILogger<JornadaService> _logger;

    public JornadaService(NpgsqlDataSource dataSource, ILogger<JornadaService> logger)
    {
        _dataSource = dataSource;
        _logger = logger;
    }

    public async Task<Result<ApiResponse<JornadaDto>>> CriarJornadaAsync(CriarJornadaRequest request)
    {
        try
        {
            await using var connection = await _dataSource.OpenConnectionAsync();

            var sql = @"
                INSERT INTO mcp_intellicare.jornadas_ec (
                    paciente_id, paciente_nome, telefone_whatsapp, data_alta, unidade_origem, status
                ) VALUES (
                    $1, $2, $3, $4, $5, 'ATIVA'
                ) RETURNING id, paciente_id, paciente_nome, telefone_whatsapp, data_alta, unidade_origem, status, created_at, updated_at";

            await using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue(request.PacienteId);
            cmd.Parameters.AddWithValue(request.PacienteNome);
            cmd.Parameters.AddWithValue(request.TelefoneWhatsapp);
            cmd.Parameters.AddWithValue(request.DataAlta);
            cmd.Parameters.AddWithValue(request.UnidadeOrigem ?? (object)DBNull.Value);

            await using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                var jornada = new JornadaDto
                {
                    Id = reader.GetGuid(0),
                    PacienteId = reader.GetString(1),
                    PacienteNome = reader.GetString(2),
                    TelefoneWhatsapp = reader.GetString(3),
                    DataAlta = reader.GetDateTime(4),
                    UnidadeOrigem = reader.IsDBNull(5) ? null : reader.GetString(5),
                    Status = reader.GetString(6),
                    CreatedAt = reader.GetDateTime(7),
                    UpdatedAt = reader.GetDateTime(8)
                };

                // Criar contexto inicial C21 (Boas-vindas)
                await CriarContextoInicialAsync(jornada.Id);

                _logger.LogInformation("Jornada criada com sucesso: {JornadaId}", jornada.Id);

                var response = new ApiResponse<JornadaDto>(true, "Jornada criada com sucesso.", jornada);
                return Result.Ok(response);
            }

            return Result.Fail(new Error("Falha ao criar jornada"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar jornada para paciente {PacienteId}", request.PacienteId);
            return Result.Fail(new Error($"Erro ao criar jornada: {ex.Message}"));
        }
    }

    public async Task<Result<ApiResponse<JornadaDto>>> BuscarPorIdAsync(Guid id)
    {
        try
        {
            await using var connection = await _dataSource.OpenConnectionAsync();

            var sql = @"
                SELECT id, paciente_id, paciente_nome, telefone_whatsapp, data_alta, unidade_origem, status, created_at, updated_at
                FROM mcp_intellicare.jornadas_ec
                WHERE id = $1";

            await using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue(id);

            await using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                var jornada = new JornadaDto
                {
                    Id = reader.GetGuid(0),
                    PacienteId = reader.GetString(1),
                    PacienteNome = reader.GetString(2),
                    TelefoneWhatsapp = reader.GetString(3),
                    DataAlta = reader.GetDateTime(4),
                    UnidadeOrigem = reader.IsDBNull(5) ? null : reader.GetString(5),
                    Status = reader.GetString(6),
                    CreatedAt = reader.GetDateTime(7),
                    UpdatedAt = reader.GetDateTime(8)
                };

                var response = new ApiResponse<JornadaDto>(true, "Jornada encontrada com sucesso.", jornada);
                return Result.Ok(response);
            }

            return Result.Fail(new NotFoundError($"Jornada com ID {id} não encontrada"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar jornada {JornadaId}", id);
            return Result.Fail(new Error($"Erro ao buscar jornada: {ex.Message}"));
        }
    }

    public async Task<Result<ApiResponse<IEnumerable<JornadaDto>>>> ListarJornadasAsync(int pagina = 1, int tamanho = 10)
    {
        try
        {
            await using var connection = await _dataSource.OpenConnectionAsync();

            var offset = (pagina - 1) * tamanho;
            var sql = @"
                SELECT id, paciente_id, paciente_nome, telefone_whatsapp, data_alta, unidade_origem, status, created_at, updated_at
                FROM mcp_intellicare.jornadas_ec
                ORDER BY created_at DESC
                LIMIT $1 OFFSET $2";

            await using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue(tamanho);
            cmd.Parameters.AddWithValue(offset);

            var jornadas = new List<JornadaDto>();
            await using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                jornadas.Add(new JornadaDto
                {
                    Id = reader.GetGuid(0),
                    PacienteId = reader.GetString(1),
                    PacienteNome = reader.GetString(2),
                    TelefoneWhatsapp = reader.GetString(3),
                    DataAlta = reader.GetDateTime(4),
                    UnidadeOrigem = reader.IsDBNull(5) ? null : reader.GetString(5),
                    Status = reader.GetString(6),
                    CreatedAt = reader.GetDateTime(7),
                    UpdatedAt = reader.GetDateTime(8)
                });
            }

            var response = new ApiResponse<IEnumerable<JornadaDto>>(true, "Jornadas listadas com sucesso.", jornadas);
            return Result.Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao listar jornadas");
            return Result.Fail(new Error($"Erro ao listar jornadas: {ex.Message}"));
        }
    }

    public async Task<Result<ApiResponse<IEnumerable<JornadaDto>>>> BuscarPorPacienteAsync(string pacienteId)
    {
        try
        {
            await using var connection = await _dataSource.OpenConnectionAsync();

            var sql = @"
                SELECT id, paciente_id, paciente_nome, telefone_whatsapp, data_alta, unidade_origem, status, created_at, updated_at
                FROM mcp_intellicare.jornadas_ec
                WHERE paciente_id = $1
                ORDER BY data_alta DESC";

            await using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue(pacienteId);

            var jornadas = new List<JornadaDto>();
            await using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                jornadas.Add(new JornadaDto
                {
                    Id = reader.GetGuid(0),
                    PacienteId = reader.GetString(1),
                    PacienteNome = reader.GetString(2),
                    TelefoneWhatsapp = reader.GetString(3),
                    DataAlta = reader.GetDateTime(4),
                    UnidadeOrigem = reader.IsDBNull(5) ? null : reader.GetString(5),
                    Status = reader.GetString(6),
                    CreatedAt = reader.GetDateTime(7),
                    UpdatedAt = reader.GetDateTime(8)
                });
            }

            var response = new ApiResponse<IEnumerable<JornadaDto>>(true, "Jornadas encontradas com sucesso.", jornadas);
            return Result.Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar jornadas do paciente {PacienteId}", pacienteId);
            return Result.Fail(new Error($"Erro ao buscar jornadas: {ex.Message}"));
        }
    }

    public async Task<Result<ApiResponse<ContextoAtivoDto>>> BuscarContextoAtivoAsync(Guid jornadaId)
    {
        try
        {
            await using var connection = await _dataSource.OpenConnectionAsync();

            var sql = @"
                SELECT id, jornada_id, contexto_codigo, status, iniciado_em, concluido_em
                FROM mcp_intellicare.contextos_ativos
                WHERE jornada_id = $1 AND status = 'ATIVO'
                ORDER BY iniciado_em DESC
                LIMIT 1";

            await using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue(jornadaId);

            await using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                var contexto = new ContextoAtivoDto
                {
                    Id = reader.GetGuid(0),
                    JornadaId = reader.GetGuid(1),
                    ContextoCodigo = reader.GetString(2),
                    Status = reader.GetString(3),
                    IniciadoEm = reader.GetDateTime(4),
                    ConcluidoEm = reader.IsDBNull(5) ? null : reader.GetDateTime(5)
                };

                var response = new ApiResponse<ContextoAtivoDto>(true, "Contexto ativo encontrado.", contexto);
                return Result.Ok(response);
            }

            return Result.Fail(new NotFoundError($"Nenhum contexto ativo encontrado para a jornada {jornadaId}"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar contexto ativo da jornada {JornadaId}", jornadaId);
            return Result.Fail(new Error($"Erro ao buscar contexto ativo: {ex.Message}"));
        }
    }

    private async Task CriarContextoInicialAsync(Guid jornadaId)
    {
        try
        {
            await using var connection = await _dataSource.OpenConnectionAsync();

            var sql = @"
                INSERT INTO mcp_intellicare.contextos_ativos (
                    jornada_id, contexto_codigo, status, dados
                ) VALUES (
                    $1, 'C21', 'ATIVO', '{""mensagem"": ""Contexto inicial de boas-vindas""}'::jsonb
                )";

            await using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue(jornadaId);

            await cmd.ExecuteNonQueryAsync();

            _logger.LogInformation("Contexto inicial C21 criado para jornada {JornadaId}", jornadaId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar contexto inicial para jornada {JornadaId}", jornadaId);
            throw;
        }
    }
}
