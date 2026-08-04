namespace ContentParser.Application.Features.ParseContent;

public class ParseContentResponse
{
    public required string Status { get; init; }
    public required int Count { get; init; }
    public required IReadOnlyCollection<IReadOnlyDictionary<string, string>> Data { get; init; }
}