using Chatbot.Geralda.Shared.Common;
using Chatbot.Geralda.Shared.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace Chatbot.Geralda.ApiService.Features.Jornadas;

/// <summary>
/// Endpoints para gerenciamento de jornadas de Coordenação da Transição do Cuidado.
/// </summary>
public static class JornadasEndpoints
{
    /// <summary>
    /// Mapeia os endpoints de jornadas para o pipeline de rotas.
    /// </summary>
    /// <param name="app">O construtor de rotas da aplicação.</param>
    /// <returns>Um <see cref="RouteGroupBuilder"/> configurado com todos os endpoints de jornadas.</returns>
    public static RouteGroupBuilder MapJornadasEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/jornadas")
                       .WithTags("Jornadas MCP");

        // POST /api/jornadas
        /// <summary>
        /// Cria uma nova jornada de Coordenação da Transição do Cuidado.
        /// </summary>
        /// <param name="request">Dados da jornada a ser criada.</param>
        /// <param name="service">Serviço de jornadas.</param>
        /// <returns>
        /// Retorna <see cref="ApiResponse{JornadaDto}"/> com os dados da jornada criada.
        /// </returns>
        /// <response code="201">Jornada criada com sucesso.</response>
        /// <response code="400">Dados inválidos na requisição.</response>
        group.MapPost("/", async (CriarJornadaRequest request, IJornadaService service) =>
        {
            var result = await service.CriarJornadaAsync(request);
            if (result.IsSuccess)
                return Results.Created($"/api/jornadas/{result.Value.Dados.Id}", result.Value);

            return result.ToHttpResult();
        })
        .WithName("CriarJornada")
        .Produces<ApiResponse<JornadaDto>>(StatusCodes.Status201Created)
        .Produces<ApiResponse<object>>(StatusCodes.Status400BadRequest);

        // GET /api/jornadas/{id}
        /// <summary>
        /// Busca uma jornada específica pelo ID.
        /// </summary>
        /// <param name="id">ID da jornada.</param>
        /// <param name="service">Serviço de jornadas.</param>
        /// <returns>
        /// Retorna <see cref="ApiResponse{JornadaDto}"/> com os dados da jornada.
        /// </returns>
        /// <response code="200">Jornada encontrada com sucesso.</response>
        /// <response code="404">Jornada não encontrada.</response>
        group.MapGet("/{id}", async (Guid id, IJornadaService service) =>
        {
            var result = await service.BuscarPorIdAsync(id);
            if (result.IsSuccess)
                return Results.Ok(result.Value);

            return result.ToHttpResult();
        })
        .WithName("BuscarJornadaPorId")
        .Produces<ApiResponse<JornadaDto>>(StatusCodes.Status200OK)
        .Produces<ApiResponse<object>>(StatusCodes.Status404NotFound);

        // GET /api/jornadas
        /// <summary>
        /// Lista jornadas com paginação.
        /// </summary>
        /// <param name="pagina">Número da página (padrão: 1).</param>
        /// <param name="tamanho">Tamanho da página (padrão: 10).</param>
        /// <param name="service">Serviço de jornadas.</param>
        /// <returns>
        /// Retorna <see cref="ApiResponse{IEnumerable}"/> com a lista de jornadas.
        /// </returns>
        /// <response code="200">Jornadas listadas com sucesso.</response>
        group.MapGet("/", async (
            IJornadaService service,
            [FromQuery] int pagina = 1,
            [FromQuery] int tamanho = 10) =>
        {
            var result = await service.ListarJornadasAsync(pagina, tamanho);
            if (result.IsSuccess)
                return Results.Ok(result.Value);

            return result.ToHttpResult();
        })
        .WithName("ListarJornadas")
        .Produces<ApiResponse<IEnumerable<JornadaDto>>>(StatusCodes.Status200OK);

        // GET /api/jornadas/paciente/{pacienteId}
        /// <summary>
        /// Busca todas as jornadas de um paciente específico.
        /// </summary>
        /// <param name="pacienteId">ID do paciente.</param>
        /// <param name="service">Serviço de jornadas.</param>
        /// <returns>
        /// Retorna <see cref="ApiResponse{IEnumerable}"/> com as jornadas do paciente.
        /// </returns>
        /// <response code="200">Jornadas encontradas com sucesso.</response>
        group.MapGet("/paciente/{pacienteId}", async (string pacienteId, IJornadaService service) =>
        {
            var result = await service.BuscarPorPacienteAsync(pacienteId);
            if (result.IsSuccess)
                return Results.Ok(result.Value);

            return result.ToHttpResult();
        })
        .WithName("BuscarJornadasPorPaciente")
        .Produces<ApiResponse<IEnumerable<JornadaDto>>>(StatusCodes.Status200OK);

        // GET /api/jornadas/{jornadaId}/contexto-ativo
        /// <summary>
        /// Busca o contexto ativo de uma jornada específica.
        /// </summary>
        /// <param name="jornadaId">ID da jornada.</param>
        /// <param name="service">Serviço de jornadas.</param>
        /// <returns>
        /// Retorna <see cref="ApiResponse{ContextoAtivoDto}"/> com o contexto ativo.
        /// </returns>
        /// <response code="200">Contexto ativo encontrado.</response>
        /// <response code="404">Nenhum contexto ativo encontrado.</response>
        group.MapGet("/{jornadaId}/contexto-ativo", async (Guid jornadaId, IJornadaService service) =>
        {
            var result = await service.BuscarContextoAtivoAsync(jornadaId);
            if (result.IsSuccess)
                return Results.Ok(result.Value);

            return result.ToHttpResult();
        })
        .WithName("BuscarContextoAtivo")
        .Produces<ApiResponse<ContextoAtivoDto>>(StatusCodes.Status200OK)
        .Produces<ApiResponse<object>>(StatusCodes.Status404NotFound);

        return group;
    }
}
