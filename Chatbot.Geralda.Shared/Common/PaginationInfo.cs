namespace Chatbot.Geralda.Shared.Common;

/// <summary>
/// Contém os metadados de paginação para uma resposta de lista.
/// </summary>
public record PaginationInfo(
    int PaginaAtual,
    int ItensPorPagina,
    int TotalItens
);