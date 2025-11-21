namespace Chatbot.Geralda.ApiService.Features;

/// <summary>
/// DTO simplificado para listagens
/// </summary>
public class EstabelecimentoCnesListDto
{
    public string? CNES { get; set; }
    public string? NomeFantasia { get; set; }
    public string? TipoUnidade { get; set; }
    public string? Municipio { get; set; }
    public string? UF { get; set; }
    public string? Telefone { get; set; }
}