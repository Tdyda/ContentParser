using ContentParser.Api.Features.Parser;

namespace ContentParser.Api.Host;

internal static class ApiEndpoints
{
    internal static WebApplication MapApiEndpoints(this WebApplication app)
    {
        app.MapParserEndpoints();

        return app;
    }
}