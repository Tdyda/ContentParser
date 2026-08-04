using Microsoft.OpenApi;

namespace ContentParser.Api.OpenApi;

internal static class OpenApiConfiguration
{
    internal static IServiceCollection AddCustomOpenApi(this IServiceCollection services)
    {
        services.AddOpenApi(OpenApiDocs.Public, o =>
        {
            o.ShouldInclude = d => d.GroupName == OpenApiDocs.Public;
            o.AddDocumentTransformer((doc, _, _) =>
            {
                doc.Info = new OpenApiInfo { Title = "Public API", Version = "v1" };
                AddSecuritySchemes(doc);
                SetDocSecurity(doc, OpenApiDocs.BasicSchemeId);
                doc.Security = null;
                return Task.CompletedTask;
            });
        });
        return services;
    }

    private static void AddSecuritySchemes(OpenApiDocument doc)
    {
        doc.Components ??= new OpenApiComponents();
        doc.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();

        doc.Components.SecuritySchemes[OpenApiDocs.BasicSchemeId] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "basic"
        };
    }

    private static void SetDocSecurity(OpenApiDocument doc, string schemeId)
    {
        doc.Security =
        [
            new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(schemeId, doc)] = []
            }
        ];

        doc.SetReferenceHostDocument();
    }
}