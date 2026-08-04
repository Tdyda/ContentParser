using ContentParser.Api.Features.Parser.ParseContent;

namespace ContentParser.Api.Features.Parser;

internal static class ParserEndpoints
{
    internal static IEndpointRouteBuilder MapParserEndpoints(this IEndpointRouteBuilder app)
    {
        var parser = app.MapGroup("/api/v1")
            .WithTags("Parser");

        ParseContentEndpoint.Map(parser);

        return app;
    }
}