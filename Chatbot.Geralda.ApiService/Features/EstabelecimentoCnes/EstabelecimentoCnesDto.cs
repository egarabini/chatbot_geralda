namespace Chatbot.Geralda.ApiService.Features;

/// <summary>
/// DTO para representar um estabelecimento de saúde do CNES
/// </summary>
public class EstabelecimentoCnesDto
{
        public string? CNES { get; set; }
        public string? NomeFantasia { get; set; }
        public string? NomeFantasiaAbreviado { get; set; }
        public string? RazaoSocial { get; set; }
        
        // Documentação
        public string? CNPJ { get; set; }
        public string? CNPJMantenedora { get; set; }
        public string? CPF { get; set; }
        
        // Contato
        public string? Telefone { get; set; }
        public string? Fax { get; set; }
        public string? Email { get; set; }
        public string? URL { get; set; }
        
        // Endereço
        public EnderecoCnesDto? Endereco { get; set; }
        
        // Classificação
        public string? TipoUnidade { get; set; }
        public string? CodigoTipoUnidade { get; set; }
        public string? TipoEstabelecimento { get; set; }
        public string? NaturezaJuridica { get; set; }
        public string? AtividadePrincipal { get; set; }
        
        // Localização Administrativa
        public string? RegiaoSaude { get; set; }
        public string? MicroRegiao { get; set; }
        public string? DistritoSanitario { get; set; }
        
        // Funcionamento
        public string? TurnoAtendimento { get; set; }
        public bool? EstabelecimentoSempreAberto { get; set; }
        
        // Gestão
        public string? TipoGestao { get; set; }
        public string? TipoAbrangencia { get; set; }
        
        // Status
        public bool? ConexaoInternet { get; set; }
        public bool? ContratoFormalizado { get; set; }
        public bool? Coworking { get; set; }
        
        // Geolocalização
        public string? Latitude { get; set; }
        public string? Longitude { get; set; }
        public DateTime? DataAtualizacaoGeo { get; set; }
        
        // Metadados
        public DateTime? DataAtualizacao { get; set; }
        public string? DataReferencia { get; set; }
}

/// <summary>
/// DTO para representar o endereço de um estabelecimento
/// </summary>
public class EnderecoCnesDto
{
    /// <summary>
    /// Nome do logradouro (rua, avenida, etc)
    /// </summary>
    public string? Logradouro { get; set; }
    
    /// <summary>
    /// Número do endereço
    /// </summary>
    public string? Numero { get; set; }
    
    /// <summary>
    /// Nome do bairro
    /// </summary>
    public string? Bairro { get; set; }
    
    /// <summary>
    /// Nome do município
    /// </summary>
    public string? Municipio { get; set; }
    
    /// <summary>
    /// Sigla da Unidade Federativa (estado)
    /// </summary>
    public string? UF { get; set; }
    
    /// <summary>
    /// Código de Endereçamento Postal
    /// </summary>
    public string? CEP { get; set; }
}