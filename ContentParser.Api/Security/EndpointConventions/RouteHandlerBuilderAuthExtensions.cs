using ContentParser.Api.OpenApi;

namespace ContentParser.Api.Security.EndpointConventions;

internal static class RouteHandlerBuilderAuthExtensions
{
    internal static RouteHandlerBuilder WithPublic(this RouteHandlerBuilder b)
    {
        return b.WithGroupName(OpenApiDocs.Public)
            .AllowAnonymous();
    }

    public static RouteGroupBuilder WithPublic(this RouteGroupBuilder g)
    {
        return g.WithGroupName(OpenApiDocs.Public)
            .AllowAnonymous();
    }
}