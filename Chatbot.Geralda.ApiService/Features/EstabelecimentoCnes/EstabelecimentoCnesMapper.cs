using Npgsql;
namespace Chatbot.Geralda.ApiService.Features;

public static class EstabelecimentoCnesMapper
{

    /// <summary>
    /// Mapeia um NpgsqlDataReader para Listagem de EstabelecimentoCnesDto
    /// </summary>
    public static EstabelecimentoSimplesDto MapearParaCnesSimplesDto(this NpgsqlDataReader reader)
    {
        return new EstabelecimentoSimplesDto
        {
            CNES = ObterString(reader, "co_cnes"),
            NomeFantasia = ObterString(reader, "no_fantasia")
        };
    }
    /// <summary>
    /// Mapeia um NpgsqlDataReader para Listagem de EstabelecimentoCnesDto
    /// </summary>
    public static EstabelecimentoCnesListDto MapearParaCnesDto(this NpgsqlDataReader reader)
    {
        return new EstabelecimentoCnesListDto
        {
            CNES = ObterString(reader, "co_cnes"),
            NomeFantasia = ObterString(reader, "no_fantasia"),
            TipoUnidade = ObterString(reader, "tp_unidade"),
            Municipio = ObterString(reader, "co_municipio_gestor"),
            UF = ObterString(reader, "co_estado_gestor"),
            Telefone = ObterString(reader, "nu_telefone")
        };
    }

    /// <summary>
    /// Mapeia um NpgsqlDataReader para EstabelecimentoCompletoCnesDto
    /// </summary>
    public static EstabelecimentoCnesDto MapearParaCnesDtoCompleto(this NpgsqlDataReader reader)
    {
        return new EstabelecimentoCnesDto
        {
            CNES = ObterString(reader, "co_cnes"),
            NomeFantasia = ObterString(reader, "no_fantasia"),
            NomeFantasiaAbreviado = ObterString(reader, "no_fantasia_abrev"),
            RazaoSocial = ObterString(reader, "no_razao_social"),
            CNPJ = ObterString(reader, "nu_cnpj"),
            CNPJMantenedora = ObterString(reader, "nu_cnpj_mantenedora"),
            CPF = ObterString(reader, "nu_cpf"),
            Telefone = ObterString(reader, "nu_telefone"),
            Fax = ObterString(reader, "nu_fax"),
            Email = ObterString(reader, "no_email"),
            URL = ObterString(reader, "no_url"),
            Endereco = new EnderecoCnesDto
            {
                Logradouro = ObterString(reader, "no_logradouro"),
                Numero = ObterString(reader, "nu_endereco"),
                Bairro = ObterString(reader, "no_bairro"),
                CEP = ObterString(reader, "co_cep"),
                Municipio = ObterString(reader, "co_municipio_gestor"),
                UF = ObterString(reader, "co_estado_gestor")
            },
            TipoUnidade = ObterString(reader, "tp_unidade"),
            CodigoTipoUnidade = ObterString(reader, "co_tipo_unidade"),
            TipoEstabelecimento = ObterString(reader, "co_tipo_estabelecimento"),
            NaturezaJuridica = ObterString(reader, "co_natureza_jur"),
            AtividadePrincipal = ObterString(reader, "co_atividade_principal"),
            RegiaoSaude = ObterString(reader, "co_regiao_saude"),
            MicroRegiao = ObterString(reader, "co_micro_regiao"),
            DistritoSanitario = ObterString(reader, "co_distrito_sanitario"),
            TurnoAtendimento = ObterString(reader, "co_turno_atendimento"),
            EstabelecimentoSempreAberto = ObterBoolean(reader, "tp_estab_sempre_aberto"),
            TipoGestao = ObterString(reader, "tp_gestao"),
            TipoAbrangencia = ObterString(reader, "co_tipo_abrangencia"),
            ConexaoInternet = ObterBoolean(reader, "st_conexao_internet"),
            ContratoFormalizado = ObterBoolean(reader, "st_contrato_formalizado"),
            Coworking = ObterBoolean(reader, "st_coworking"),
            Latitude = ObterString(reader, "nu_latitude"),
            Longitude = ObterString(reader, "nu_longitude"),
            DataAtualizacaoGeo = ObterDateTime(reader, "dt_atu_geo"),
            DataAtualizacao = ObterDateTime(reader, "dt_atualizacao")//, DataReferencia = ObterString(reader, "data_referencia")
        };
    }

    private static string? ObterString(NpgsqlDataReader reader, string coluna)
    {
        try
        {
            var ordinal = reader.GetOrdinal(coluna);
            return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
        }
        catch
        {
            return null;
        }
    }

    private static bool? ObterBoolean(NpgsqlDataReader reader, string coluna)
    {
        try
        {
            var ordinal = reader.GetOrdinal(coluna);
            if (reader.IsDBNull(ordinal)) return null;

            var valor = reader.GetString(ordinal);
            return valor?.ToUpper() == "S" || valor == "1";
        }
        catch
        {
            return null;
        }
    }

    private static DateTime? ObterDateTime(NpgsqlDataReader reader, string coluna)
    {
        try
        {
            var ordinal = reader.GetOrdinal(coluna);
            return reader.IsDBNull(ordinal) ? null : reader.GetDateTime(ordinal);
        }
        catch
        {
            return null;
        }
    }
}
