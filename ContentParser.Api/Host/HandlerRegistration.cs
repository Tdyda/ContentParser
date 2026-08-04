using ContentParser.Application.Features.ParseContent;

namespace ContentParser.Api.Host;

internal static class HandlerRegistration
{
    public static IServiceCollection AddFeatureHandlers(this IServiceCollection services)
    {
        services.AddScoped<ParseContentHandler>();

        return services;
    }
}