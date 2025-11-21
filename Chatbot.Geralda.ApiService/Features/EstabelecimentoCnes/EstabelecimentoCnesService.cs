using Chatbot.Geralda.ApiService.Features;
using Chatbot.Geralda.Shared.Common;
using Chatbot.Geralda.Shared.Models;
using FluentResults;
using Microsoft.Extensions.Caching.Memory;
using Npgsql;

namespace Chatbot.Geralda.ApiService.Features;

public interface IEstabelecimentoCnesService
{
    Task<Result<ApiResponse<EstabelecimentoSimplesDto>>> BuscarPorCnesSimplesAsync(string numeroCnes);
    Task<Result<ApiResponse<EstabelecimentoCnesDto>>> BuscarPorCnesAsync(string numeroCnes);
    Task<Result<ApiResponse<IEnumerable<EstabelecimentoCnesListDto>>>> BuscarPorMunicipioAsync(string codigoMunicipio, int limite = 50);
    Task<Result<ApiResponse<IEnumerable<EstabelecimentoCnesListDto>>>> BuscarPorNomeAsync(string termo, int limite = 20);
}   
public class EstabelecimentoCnesService: IEstabelecimentoCnesService
{
    private readonly NpgsqlDataSource _dataSource;
    private readonly IMemoryCache _cache;
    private readonly ILogger<EstabelecimentoCnesService> _logger;

    public EstabelecimentoCnesService(
        NpgsqlDataSource dataSource,
        IMemoryCache cache,
        ILogger<EstabelecimentoCnesService> logger)
    {
        _dataSource = dataSource;
        _cache = cache;
        _logger = logger;
    }
    public async Task<Result<ApiResponse<EstabelecimentoSimplesDto>>> BuscarPorCnesSimplesAsync(string numeroCnes)
    {
        var cacheKey = $"CNES_{numeroCnes}_Simples";

        var responseDto = await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(24);
            entry.Priority = CacheItemPriority.Normal;

            await using var cmd = _dataSource.CreateCommand(@"
                SELECT 
                    co_cnes,
                    no_fantasia
                FROM cnes.tb_estabelecimento
                WHERE co_cnes = $1
            ");
            cmd.Parameters.AddWithValue(numeroCnes);

            await using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return reader.MapearParaCnesSimplesDto();
            }
            return null;
        });

        if (responseDto is null)
        {
            return Result.Fail(new NotFoundError($"Estabelecimento com CNES '{numeroCnes}' não foi encontrado."));
        }

        var response = new ApiResponse<EstabelecimentoSimplesDto>(true, "Estabelecimento encontrado com sucesso.", responseDto);
        return Result.Ok(response);
    }
    public async Task<Result<ApiResponse<EstabelecimentoCnesDto>>> BuscarPorCnesAsync(string numeroCnes)
    {
        var cacheKey = $"CNES_{numeroCnes}";

        var responseDto= await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(24);
            entry.Priority = CacheItemPriority.Normal;

            await using var cmd = _dataSource.CreateCommand(@"
                SELECT 
                    co_cnes,
                    no_fantasia,
                    no_fantasia_abrev,
                    no_razao_social,
                    nu_cnpj,
                    nu_cnpj_mantenedora,
                    nu_cpf,
                    nu_telefone,
                    nu_fax,
                    no_email,
                    no_url,
                    no_logradouro,
                    nu_endereco,
                    no_bairro,
                    co_cep,
                    co_municipio_gestor,
                    co_estado_gestor,
                    tp_unidade,
                    co_tipo_unidade,
                    co_tipo_estabelecimento,
                    co_natureza_jur,
                    co_atividade_principal,
                    co_regiao_saude,
                    co_micro_regiao,
                    co_distrito_sanitario,
                    co_turno_atendimento,
                    tp_estab_sempre_aberto,
                    tp_gestao,
                    co_tipo_abrangencia,
                    st_conexao_internet,
                    st_contrato_formalizado,
                    st_coworking,
                    nu_latitude,
                    nu_longitude,
                    dt_atu_geo,
                    dt_atualizacao
                FROM cnes.tb_estabelecimento
                WHERE co_cnes = $1
            ");
            cmd.Parameters.AddWithValue(numeroCnes);

            await using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return reader.MapearParaCnesDtoCompleto(); 
            }
            return null;
        });

        if (responseDto is null)
        {
            return Result.Fail(new NotFoundError($"Estabelecimento com CNES '{numeroCnes}' não foi encontrado."));
        }

        var response = new ApiResponse<EstabelecimentoCnesDto>(true, "Estabelecimento encontrado com sucesso.", responseDto);
        return Result.Ok(response);
    }

    public async Task<Result<ApiResponse<IEnumerable<EstabelecimentoCnesListDto>>>> BuscarPorMunicipioAsync(string codigoMunicipio, int limite = 50)
    {
        await using var cmd = _dataSource.CreateCommand(@"
            SELECT 
                co_cnes,
                no_fantasia,
                no_razao_social,
                nu_cnpj,
                nu_telefone,
                no_logradouro,
                nu_endereco,
                no_bairro,
                co_cep,
                co_municipio_gestor,
                co_estado_gestor,
                tp_unidade
            FROM cnes.tb_estabelecimento
            WHERE co_municipio_gestor = $1
            ORDER BY no_fantasia
            LIMIT $2
        ");
        cmd.Parameters.AddWithValue(codigoMunicipio);
        cmd.Parameters.AddWithValue(limite);

        var estabelecimentos = new List<EstabelecimentoCnesListDto>();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            estabelecimentos.Add(reader.MapearParaCnesDto());
        }

        if (estabelecimentos.Count == 0)
        {
            return Result.Fail(new NotFoundError($"Nenhum estabelecimento encontrado para o município '{codigoMunicipio}'."));
        }

        var response = new ApiResponse<IEnumerable<EstabelecimentoCnesListDto>>(true, "Estabelecimentos encontrados com sucesso.", estabelecimentos);
        return Result.Ok(response);
    }

    public async Task<Result<ApiResponse<IEnumerable<EstabelecimentoCnesListDto>>>> BuscarPorNomeAsync(string termo, int limite = 20)
    {
        await using var cmd = _dataSource.CreateCommand(@"
            SELECT 
                co_cnes,
                no_fantasia,
                no_razao_social,
                nu_cnpj,
                nu_telefone,
                no_logradouro,
                nu_endereco,
                no_bairro,
                co_cep,
                co_municipio_gestor,
                co_estado_gestor,
                tp_unidade
            FROM cnes.tb_estabelecimento
            WHERE 
                to_tsvector('portuguese', no_fantasia) @@ plainto_tsquery('portuguese', $1)
                OR to_tsvector('portuguese', no_razao_social) @@ plainto_tsquery('portuguese', $1)
            ORDER BY 
                ts_rank(to_tsvector('portuguese', no_fantasia), plainto_tsquery('portuguese', $1)) DESC
            LIMIT $2
        ");
        cmd.Parameters.AddWithValue(termo);
        cmd.Parameters.AddWithValue(limite);

        var estabelecimentos = new List<EstabelecimentoCnesListDto>();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            estabelecimentos.Add(reader.MapearParaCnesDto());
        }

        if (estabelecimentos.Count == 0)
        {
            return Result.Fail(new NotFoundError($"Nenhum estabelecimento encontrado com o termo '{termo}'."));
        }

        var response = new ApiResponse<IEnumerable<EstabelecimentoCnesListDto>>(true, "Estabelecimentos encontrados com sucesso.", estabelecimentos);
        return Result.Ok(response);
    }

}
