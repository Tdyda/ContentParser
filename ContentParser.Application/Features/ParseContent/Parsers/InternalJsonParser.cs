using System.Text.Json;
using ContentParser.Application.Common.Errors;
using CSharpFunctionalExtensions;

namespace ContentParser.Application.Features.ParseContent.Parsers;

internal sealed class InternalJsonParser
{
    internal static Result<List<IReadOnlyDictionary<string, string>>, AppError> Parse(string content)
    {
        try
        {
            var parsedContent = JsonSerializer.Deserialize<List<Dictionary<string, string>>>(content);

            if (parsedContent is null)
                return AppErrors.Validation(
                    "content", "The decoded content field does not contain valid INTERNAL_JSON data.");

            if (parsedContent.Count > ParseContentLimits.MaxParsedItems)
                return AppErrors.Validation("content",
                    $"INTERNAL_JSON exceeds the maximum number of objects: {ParseContentLimits.MaxParsedItems}.");

            return parsedContent
                .Cast<IReadOnlyDictionary<string, string>>()
                .ToList();
        }
        catch (JsonException)
        {
            return AppErrors.Validation("content", "The decoded content field must contain valid INTERNAL_JSON.");
        }
    }
}
