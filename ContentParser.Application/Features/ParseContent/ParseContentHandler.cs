using ContentParser.Application.Common.Errors;
using ContentParser.Application.Features.ParseContent.Parsers;
using ContentParser.Core.Enums;
using ContentParser.Core.ValueObjects;
using CSharpFunctionalExtensions;

namespace ContentParser.Application.Features.ParseContent;

public sealed class ParseContentHandler
{
    public Result<ParseContentResponse,
        AppError> Handle(ParseContentCommand command)
    {
        if (command.Content.Length > ParseContentLimits.MaxBase64ContentLength)
            return AppErrors.Validation("content",
                $"The content field exceeds the maximum Base64 length of {ParseContentLimits.MaxBase64ContentLength} characters.");

        var result = Base64Content.Create(command.Content);

        if (result.IsFailure) return AppErrors.Validation("content", result.Error);

        var content = result.Value.Value;
        List<IReadOnlyDictionary<string, string>> parsedContent;

        switch (command.Type)
        {
            case ContentType.Csv:
                var parseCsvResult = CsvParser.Parse(content);
                if (parseCsvResult.IsFailure)
                    return Result.Failure<ParseContentResponse, AppError>(parseCsvResult.Error);
                parsedContent = parseCsvResult.Value;
                break;

            case ContentType.InternalJson:
                var parseInternalJsonResult = InternalJsonParser.Parse(content);
                if (parseInternalJsonResult.IsFailure)
                    return Result.Failure<ParseContentResponse, AppError>(parseInternalJsonResult.Error);
                parsedContent = parseInternalJsonResult.Value;
                break;

            default:
                return AppErrors.Validation("type", "Unsupported content type.");
        }


        var response = new ParseContentResponse
        {
            Status = "success",
            Count = parsedContent.Count,
            Data = parsedContent
        };

        return Result.Success<ParseContentResponse, AppError>(response);
    }
}
