namespace ContentParser.Application.Features.ParseContent;

public static class ParseContentLimits
{
    public const int MaxDecodedContentBytes = 1 * 1024 * 1024;
    public const int MaxBase64ContentLength = ((MaxDecodedContentBytes + 2) / 3) * 4;
    public const int MaxParsedItems = 10_000;
    public const int MaxRequestBodyBytes = MaxBase64ContentLength + 4 * 1024;
}
