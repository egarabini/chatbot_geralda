namespace Chatbot.Geralda.Shared.Common;
///// <summary>
///// Envelope padrão para todas as respostas da API.
///// </summary>
///// <param name="Sucesso">Indica se a operação foi bem-sucedida.</param>
///// <param name="Mensagem">Uma mensagem amigável para o usuário final.</param>
///// <param name="Dados">O payload da resposta (um objeto ou uma lista).</param>
///// <param name="Erros">Uma lista de mensagens de erro técnicas (para desenvolvedores).</param>
///// <param name="Paginacao">Metadados de paginação, quando aplicável.</param>
///// <typeparam name="T">O tipo do payload em 'Dados'.</typeparam>
//public record ApiResponse<T>(
//    bool Sucesso,
//    string Mensagem,
//    T? Dados,
//    IEnumerable<string>? Erros = null,
//    PaginationInfo? Paginacao = null
//);
public class ApiResponse<T>
{
    public bool Sucesso { get; set; }
    public string Mensagem { get; set; } = string.Empty;
    public T? Dados { get; set; }
    public List<string>? Erros { get; set; }
    public PaginationInfo? Paginacao { get; set; }
    
    public ApiResponse() { }
    
    public ApiResponse(
        bool sucesso,
        string mensagem,
        T? dados = default,
        List<string>? erros = null,
        PaginationInfo? paginacao = null)
    {
        Sucesso = sucesso;
        Mensagem = mensagem;
        Dados = dados;
        Erros = erros;
        Paginacao = paginacao;
    }
}