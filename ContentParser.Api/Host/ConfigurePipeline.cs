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
        app.UseParseContentRequestSizeLimit();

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

        app.MapApiEndpoints();

        return app;
    }

    private static void UseParseContentRequestSizeLimit(this WebApplication app)
    {
        app.Use(async (context, next) =>
        {
            if (IsParseContentRequest(context) &&
                context.Request.ContentLength > ParseContentLimits.MaxRequestBodyBytes)
            {
                context.Response.StatusCode = StatusCodes.Status413PayloadTooLarge;

                var problemDetailsService = context.RequestServices
                    .GetRequiredService<IProblemDetailsService>();

                await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
                {
                    HttpContext = context,
                    ProblemDetails = new ProblemDetails
                    {
                        Status = StatusCodes.Status413PayloadTooLarge
                    }
                });

                return;
            }

            await next();
        });
    }

    private static bool IsParseContentRequest(HttpContext context)
    {
        return HttpMethods.IsPost(context.Request.Method) &&
               context.Request.Path.Equals(
                   "/api/v1/parse-content",
                   StringComparison.OrdinalIgnoreCase);
    }
}
