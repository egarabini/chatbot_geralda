using Chatbot.Geralda.Shared.Common;
using Microsoft.AspNetCore.Mvc;

namespace Chatbot.Geralda.ApiService.Features;

public static class EstabelecimentoCnesEndPoints
{
    /// <summary>
    /// Configura os endpoints para consulta de estabelecimentos de saúde do CNES.
    /// </summary>
    /// <param name="app">O construtor de rotas da aplicação.</param>
    /// <returns>Um <see cref="RouteGroupBuilder"/> configurado com todos os endpoints de estabelecimentos CNES.</returns>
    /// <remarks>
    /// Este método configura os seguintes endpoints:
    /// <list type="bullet">
    /// <item><description>GET /api/cnes/estabelecimento/{cnes} - Busca completa por código CNES</description></item>
    /// <item><description>GET /api/cnes/estabelecimento/simples/{cnes} - Busca simplificada por código CNES</description></item>
    /// <item><description>GET /api/cnes/estabelecimento/municipio/{codigo} - Lista estabelecimentos por município</description></item>
    /// <item><description>GET /api/cnes/estabelecimento/buscar - Busca estabelecimentos por nome</description></item>
    /// <item><description>GET /api/cnes/estabelecimento/health - Verifica status do arquivo CNES</description></item>
    /// </list>
    /// </remarks>
    public static RouteGroupBuilder MapEstabelecimentoCnesEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/cnes/estabelecimento")
                       .WithTags("CNES Estabelecimentos");

        // GET /api/cnes/estabelecimento/{cnes}
        /// <summary>
        /// Busca um estabelecimento de saúde pelo código CNES com informações completas.
        /// </summary>
        /// <param name="cnes">O código CNES do estabelecimento (7 dígitos).</param>
        /// <param name="service">Serviço de consulta de estabelecimentos CNES.</param>
        /// <returns>
        /// Retorna <see cref="ApiResponse{EstabelecimentoCnesDto}"/> com os dados completos do estabelecimento.
        /// </returns>
        /// <response code="200">Estabelecimento encontrado com sucesso.</response>
        /// <response code="404">Estabelecimento não encontrado.</response>
        group.MapGet("/{cnes}", async (string cnes, IEstabelecimentoCnesService service) =>
        {
            var result = await service.BuscarPorCnesAsync(cnes);
            if (result.IsSuccess)
                return Results.Ok(result.Value);
            
            // Retorna ApiResponse com sucesso=false e status 404
            var errorResponse = new ApiResponse<EstabelecimentoCnesDto>(
                false, 
                result.Errors.FirstOrDefault()?.Message ?? "Erro ao buscar estabelecimento", 
                null);
            return Results.NotFound(errorResponse);
        })
        .WithName("BuscarPorCnesCompleto")
        .Produces<ApiResponse<EstabelecimentoCnesDto>>(StatusCodes.Status200OK)
        .Produces<ApiResponse<EstabelecimentoCnesDto>>(StatusCodes.Status404NotFound);

        // GET /api/cnes/estabelecimento/simples/{cnes}
        /// <summary>
        /// Busca um estabelecimento de saúde pelo código CNES com informações simplificadas.
        /// </summary>
        /// <param name="cnes">O código CNES do estabelecimento (7 dígitos).</param>
        /// <param name="service">Serviço de consulta de estabelecimentos CNES.</param>
        /// <returns>
        /// Retorna <see cref="ApiResponse{EstabelecimentoSimplesDto}"/> com CNES e nome fantasia apenas.
        /// </returns>
        /// <response code="200">Estabelecimento encontrado com sucesso.</response>
        /// <response code="404">Estabelecimento não encontrado.</response>
        group.MapGet("/simples/{cnes}", async (string cnes, IEstabelecimentoCnesService service) =>
        {
            var result = await service.BuscarPorCnesSimplesAsync(cnes);
            if (result.IsSuccess)
                return Results.Ok(result.Value);
            
            // Retorna ApiResponse com sucesso=false e status 404
            var errorResponse = new ApiResponse<EstabelecimentoSimplesDto>(
                false, 
                result.Errors.FirstOrDefault()?.Message ?? "Erro ao buscar estabelecimento", 
                null);
            return Results.NotFound(errorResponse);
        })
       .WithName("BuscarPorCnesSimples")
        .Produces<ApiResponse<EstabelecimentoSimplesDto>>(StatusCodes.Status200OK)
        .Produces<ApiResponse<EstabelecimentoSimplesDto>>(StatusCodes.Status404NotFound);

        // GET /api/cnes/estabelecimento/municipio/{codigo}
        /// <summary>
        /// Busca uma lista de estabelecimentos de saúde em um município específico.
        /// </summary>
        /// <param name="codigo">O código IBGE do município (6 dígitos).</param>
        /// <param name="limite">Número máximo de resultados a retornar (padrão: 10).</param>
        /// <param name="service">Serviço de consulta de estabelecimentos CNES.</param>
        /// <returns>
        /// Retorna <see cref="ApiResponse{IEnumerable}"/> com a lista de estabelecimentos do município.
        /// </returns>
        /// <response code="200">Lista de estabelecimentos retornada com sucesso.</response>
        /// <response code="404">Nenhum estabelecimento encontrado para o município.</response>
        group.MapGet("/municipio/{codigo}", async (
            string codigo,
            IEstabelecimentoCnesService service,
            [FromQuery] int limite = 10) =>
        {
            var result = await service.BuscarPorMunicipioAsync(codigo, limite);
            if (result.IsSuccess)
                return Results.Ok(result.Value);
            
            // Retorna ApiResponse com sucesso=false e status 404
            var errorResponse = new ApiResponse<IEnumerable<EstabelecimentoCnesListDto>>(
                false, 
                result.Errors.FirstOrDefault()?.Message ?? "Erro ao buscar estabelecimentos", 
                null);
            return Results.NotFound(errorResponse);
        })
        .WithName("BuscarListaPorMunicipio")
        .Produces<ApiResponse<IEnumerable<EstabelecimentoCnesListDto>>>(StatusCodes.Status200OK)
        .Produces<ApiResponse<IEnumerable<EstabelecimentoCnesListDto>>>(StatusCodes.Status404NotFound);

        // GET /api/cnes/estabelecimento/buscar
        /// <summary>
        /// Busca estabelecimentos de saúde por nome (busca textual).
        /// </summary>
        /// <param name="termo">Termo de busca (mínimo 3 caracteres).</param>
        /// <param name="limite">Número máximo de resultados a retornar (padrão: 10).</param>
        /// <param name="service">Serviço de consulta de estabelecimentos CNES.</param>
        /// <returns>
        /// Retorna <see cref="ApiResponse{IEnumerable}"/> com a lista de estabelecimentos encontrados.
        /// </returns>
        /// <response code="200">Lista de estabelecimentos retornada com sucesso.</response>
        /// <response code="400">Termo de busca inválido (menos de 3 caracteres).</response>
        /// <response code="404">Nenhum estabelecimento encontrado.</response>
        group.MapGet("/buscar", async (
            [FromQuery] string termo,
            IEstabelecimentoCnesService service,
            [FromQuery] int limite = 10) =>
        {
            if (string.IsNullOrWhiteSpace(termo) || termo.Length < 3)
                return Results.BadRequest("Termo de busca deve ter no mínimo 3 caracteres");
            
            var result = await service.BuscarPorNomeAsync(termo, limite);
            if (result.IsSuccess)
                return Results.Ok(result.Value);
            
            // Retorna ApiResponse com sucesso=false e status 404
            var errorResponse = new ApiResponse<IEnumerable<EstabelecimentoCnesListDto>>(
                false, 
                result.Errors.FirstOrDefault()?.Message ?? "Erro ao buscar estabelecimentos", 
                null);
            return Results.NotFound(errorResponse);
        })
        .WithName("BuscarPorNome")
        .Produces<ApiResponse<IEnumerable<EstabelecimentoCnesListDto>>>(StatusCodes.Status200OK)
        .Produces<ApiResponse<IEnumerable<EstabelecimentoCnesListDto>>>(StatusCodes.Status404NotFound);

        // GET /api/cnes/estabelecimento/health
        /// <summary>
        /// Verifica o status do arquivo CNES e retorna informações sobre a base de dados.
        /// </summary>
        /// <param name="config">Configuração da aplicação.</param>
        /// <returns>
        /// Retorna um objeto com o status da saúde do serviço, caminho do arquivo e data de referência.
        /// </returns>
        /// <response code="200">Arquivo CNES encontrado e serviço operacional.</response>
        /// <response code="500">Arquivo CNES não encontrado.</response>
        group.MapGet("/health", (IConfiguration config) =>
        {
            var arquivo = config["CNES:ArquivoEstabelecimentos"];
            var existe = File.Exists(arquivo);

            return existe
                ? Results.Ok(new { status = "healthy", arquivo, dataReferencia = config["CNES:DataReferencia"] })
                : Results.Problem("Arquivo CNES não encontrado");
        });

        return group;
    }
}
