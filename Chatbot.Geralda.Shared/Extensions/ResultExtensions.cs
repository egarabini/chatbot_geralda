using Microsoft.AspNetCore.Http;
using Chatbot.Geralda.Shared.Common;
using Chatbot.Geralda.Shared.Models;
using FluentResults;
namespace Chatbot.Geralda.Shared.Extensions;

public static class ResultExtensions
{
    /// <summary>
    /// Converte FluentResults.Result para ApiProblemDetails
    /// </summary>
    public static ApiProblemDetails ToApiProblemDetails(this IResultBase result)
    {
        var problemDetails = new ApiProblemDetails
        {
            Status = 400,
            Title = "Bad Request"
        };

        var validationErrors = result.Errors.OfType<ValidationError>().ToList();
        if (validationErrors.Any())
        {
            problemDetails.Errors = validationErrors.Select(e => e.Message).ToArray();
        }
        else if (result.Errors.Any())
        {
            problemDetails.Detail = result.Errors.First().Message;
            if (result.Errors.First() is NotFoundError)
            {
                problemDetails.Status = 404;
                problemDetails.Title = "Not Found";
            }
        }

        return problemDetails;
    }
    
    public static object ToHttpResult<T>(this Result<ApiResponse<T>> result)
    {
        if (!result.IsSuccess)
            return result.ToApiProblemMens();

        var apiResponse = result.Value;

        if (!apiResponse.Sucesso)
            return new { mensagem = apiResponse.Mensagem, erros = apiResponse.Erros };

        return apiResponse.Dados;
    }

    public static ApiProblemDetails ToApiProblemMens(this IResultBase result)
    {
        var problemDetails = new ApiProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Bad Request"
        };

        var validationErrors = result.Errors.OfType<ValidationError>().ToList();
        if (validationErrors.Any())
        {
            problemDetails.Errors = validationErrors.Select(e => e.Message).ToArray();
        }
        else if (result.Errors.Any())
        {
            problemDetails.Detail = result.Errors.First().Message;
            if (result.Errors.First() is NotFoundError)
            {
                problemDetails.Status = StatusCodes.Status404NotFound;
                problemDetails.Title = "Not Found";
            }
        }

        return problemDetails;
    }
}

public class ApiProblemDetails
{
    public int Status { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Detail { get; set; }
    public string[]? Errors { get; set; }
}

public class ValidationError : FluentResults.Error
{
    public ValidationError(string message) : base(message) { }
}