using Microsoft.AspNetCore.Mvc;

namespace ContentParser.Api.Http;

internal static class ApiProblemCatalog
{
    public static Definition Resolve(ProblemDetails problemDetails)
    {
        return problemDetails switch
        {
            HttpValidationProblemDetails => new Definition(
                "validation",
                "Validation error.",
                "VALIDATION_ERROR",
                "The request contains invalid data."),

            { Status: StatusCodes.Status400BadRequest } => new Definition(
                "bad-request",
                "Bad request.",
                "BAD_REQUEST",
                "The request could not be processed."),

            { Status: StatusCodes.Status404NotFound } => new Definition(
                "not-found",
                "Resource not found.",
                "NOT_FOUND",
                "The requested resource was not found."),

            { Status: StatusCodes.Status405MethodNotAllowed } => new Definition(
                "method-not-allowed",
                "Method not allowed.",
                "METHOD_NOT_ALLOWED",
                "The HTTP method is not supported for the requested resource."),

            { Status: StatusCodes.Status413PayloadTooLarge } => new Definition(
                "payload-too-large",
                "Payload too large.",
                "PAYLOAD_TOO_LARGE",
                "The request body exceeds the maximum allowed size."),

            { Status: StatusCodes.Status503ServiceUnavailable } => new Definition(
                "service-unavailable",
                "Service unavailable.",
                "SERVICE_UNAVAILABLE",
                "The service is temporarily unavailable."),

            _ => new Definition(
                "internal-server-error",
                "Internal server error.",
                "INTERNAL_SERVER_ERROR",
                "An unexpected error occurred.")
        };
    }

    internal sealed record Definition(
        string Type,
        string Title,
        string Code,
        string Detail);
}
