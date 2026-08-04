using ContentParser.Application.Features.ParseContent;
using ContentParser.Api.OpenApi;
using Microsoft.AspNetCore.Mvc;
using Scalar.AspNetCore;

namespace ContentParser.Api.Host;

internal static class ConfigurePipeline
{
    internal static WebApplication UsePipeline(this WebApplication app)
    {
        app.UseExceptionHandler();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();

            app.MapScalarApiReference(o =>
            {
                o.DisableAgent();
                o.WithOpenApiRoutePattern("/openapi/{documentName}.json")
                    .AddDocument(OpenApiDocs.Public, "Public API", isDefault: true);
            });
            
            app.UseCors("DevCorsPolicy");
        }

        app.UseHttpsRedirection();

        app.UseAuthentication();
        app.UseAuthorization();

        if (app.Environment.IsDevelopment()) app.UseCors("DevCorsPolicy");

        app.MapApiEndpoints();

        return app;
    }
}
