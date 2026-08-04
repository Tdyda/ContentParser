using System.Text.Json;
using ContentParser.Api.Logging;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ContentParser.Api.Exceptions;

internal sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IProblemDetailsService problemDetailsService
) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var problemDetails = exception switch
        {
            BadHttpRequestException { StatusCode: StatusCodes.Status413PayloadTooLarge } => CreatePayloadTooLargeProblem(),
            BadHttpRequestException { InnerException: JsonException jsonException } => CreateJsonValidationProblem(
                jsonException),
            BadHttpRequestException => CreateBadRequestProblem(),
            JsonException jsonException => CreateJsonValidationProblem(jsonException),
            _ => CreateInternalServerErrorProblem()
        };

        if (problemDetails.Status is { } statusCode) httpContext.Response.StatusCode = statusCode;

        LogException(exception, httpContext.TraceIdentifier, problemDetails.Status);

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = problemDetails
        });
    }

    private static ValidationProblemDetails CreateJsonValidationProblem(JsonException exception)
    {
        var (field, message) = ResolveJsonValidationError(exception);

        return new ValidationProblemDetails(new Dictionary<string, string[]>
        {
            [field] = [message]
        })
        {
            Status = StatusCodes.Status400BadRequest
        };
    }

    private static (string Field, string Message) ResolveJsonValidationError(JsonException exception)
    {
        if (exception.Message.Contains("'type'", StringComparison.OrdinalIgnoreCase))
            return ("type", "The type field is required and must be either CSV or INTERNAL_JSON.");

        if (exception.Message.Contains("'content'", StringComparison.OrdinalIgnoreCase))
            return ("content", "The content field is required and must contain Base64-encoded data.");

        var field = string.IsNullOrWhiteSpace(exception.Path)
            ? "body"
            : exception.Path.TrimStart('$').TrimStart('.');

        if (string.Equals(field, "type", StringComparison.OrdinalIgnoreCase))
            return ("type", "The type field must be either CSV or INTERNAL_JSON.");

        if (string.Equals(field, "content", StringComparison.OrdinalIgnoreCase))
            return ("content", "The content field must be a string containing Base64-encoded data.");

        return (field, "The request body must be valid JSON matching the API contract.");
    }

    private static ValidationProblemDetails CreateBadRequestProblem()
    {
        return new ValidationProblemDetails(new Dictionary<string, string[]>
        {
            ["request"] = ["The request could not be processed."]
        })
        {
            Status = StatusCodes.Status400BadRequest
        };
    }

    private static ProblemDetails CreatePayloadTooLargeProblem()
    {
        return new ProblemDetails
        {
            Status = StatusCodes.Status413PayloadTooLarge
        };
    }

    private static ProblemDetails CreateInternalServerErrorProblem()
    {
        return new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError
        };
    }

    private void LogException(Exception exception, string traceId, int? statusCode)
    {
        if (statusCode == StatusCodes.Status400BadRequest)
        {
            logger.RequestHandlingFailedWithBadRequest(exception, traceId);

            return;
        }

        logger.UnhandledException(exception, traceId);
    }
}
