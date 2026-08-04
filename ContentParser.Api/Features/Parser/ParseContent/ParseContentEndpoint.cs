using ContentParser.Api.Http;
using ContentParser.Api.Security.EndpointConventions;
using ContentParser.Application.Common.Errors;
using ContentParser.Application.Features.ParseContent;
using CSharpFunctionalExtensions;
using Microsoft.AspNetCore.Mvc;

namespace ContentParser.Api.Features.Parser.ParseContent;

internal static class ParseContentEndpoint
{
    internal static RouteHandlerBuilder Map(RouteGroupBuilder parser)
    {
        return parser.MapPost("/parse-content",
                (
                    [FromBody] ParseContentRequest request,
                    [FromServices] ParseContentHandler handler) =>
                {
                    var result = handler.Handle(
                        request.ToParseContentCommand());

                    return result.IsFailure
                        ? Result.Failure<ParseContentResponse, AppError>(result.Error).ToHttpResult()
                        : Result.Success<ParseContentResponse, AppError>(result.Value).ToHttpResult();
                })
            .WithMetadata(new RequestSizeLimitAttribute(ParseContentLimits.MaxRequestBodyBytes))
            .WithName("ParseContent")
            .WithPublic();
    }
}
