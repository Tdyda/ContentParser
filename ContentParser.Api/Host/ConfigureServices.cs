using System.Text.Json.Serialization;
using ContentParser.Api.Exceptions;
using ContentParser.Api.Http;
using ContentParser.Api.OpenApi;
using ContentParser.Api.Security;

namespace ContentParser.Api.Host;

internal static class ConfigureServices
{
    internal static WebApplicationBuilder AddServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddCors(opt =>
            opt.AddPolicy("DevCorsPolicy", policy =>
                policy.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader()
            ));

        builder.Services.ConfigureHttpJsonOptions(opt =>
        {
            opt.SerializerOptions.Converters.Add(
                new JsonStringEnumConverter());
        });

        builder.Services.AddCustomAuth();

        builder.Services.AddCustomOpenApi();

        builder.Services.AddProblemDetails(opt =>
            opt.CustomizeProblemDetails = context =>
            {
                var pd = context.ProblemDetails;
                var definition = ApiProblemCatalog.Resolve(pd);

                pd.Type = definition.Type;
                pd.Title = definition.Title;
                pd.Detail ??= definition.Detail;
                pd.Instance ??= context.HttpContext.Request.Path;

                pd.Extensions["traceId"] = context.HttpContext.TraceIdentifier;

                if (!pd.Extensions.ContainsKey("code")) pd.Extensions["code"] = definition.Code;
            });

        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

        builder.Services.AddFeatureHandlers();

        return builder;
    }
}
