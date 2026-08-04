using ContentParser.Core.Enums;

namespace ContentParser.Application.Features.ParseContent;

public record ParseContentCommand(ContentType Type, string Content);