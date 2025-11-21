
namespace Chatbot.Geralda.Shared.Models;

public class EstabelecimentoSimplesDto
{
    public string? CNES { get; set; }
    public string? NomeFantasia { get; set; }
    public EstabelecimentoSimplesDto()
    {
    }
    public EstabelecimentoSimplesDto(string? cnes, string? nomeFantasia)
    {
        CNES = cnes;
        NomeFantasia = nomeFantasia;
    }
}
