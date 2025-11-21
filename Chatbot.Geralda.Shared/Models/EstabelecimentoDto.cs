namespace Chatbot.Geralda.Shared.Models;

public class EstabelecimentoDto
{
    public string? CNES { get; set; }
    public string? NomeFantasia { get; set; }
    public string? RazaoSocial { get; set; }
    public string? CNPJ { get; set; }
    public string? Telefone { get; set; }
    public EnderecoDto? Endereco { get; set; }
    public EstabelecimentoDto() { }
    public EstabelecimentoDto(string? cNES, string? nomeFantasia, string? razaoSocial, string? cNPJ, string? telefone, EnderecoDto? endereco)
    {
        CNES = cNES;
        NomeFantasia = nomeFantasia;
        RazaoSocial = razaoSocial;
        CNPJ = cNPJ;
        Telefone = telefone;
        Endereco = endereco;
    }
}