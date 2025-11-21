
using FluentResults;

namespace Chatbot.Geralda.Shared.Models;

/// <summary>
/// Representa um erro de validação.
/// </summary>
public class ValidationError(string message) : Error(message);

/// <summary>
/// Representa um erro de recurso não encontrado.
/// </summary>
public class NotFoundError(string message) : Error(message);