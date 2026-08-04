using ContentParser.Application.Features.ParseContent;
using ContentParser.Core.Enums;

namespace ContentParser.Api.Features.Parser.ParseContent;

public class ParseContentRequest
{
    public required ContentType Type { get; init; }
    public required string Content { get; init; }

    public ParseContentCommand ToParseContentCommand()
    {
        return new ParseContentCommand(Type, Content);
    }
}