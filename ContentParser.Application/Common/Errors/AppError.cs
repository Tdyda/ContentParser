namespace ContentParser.Application.Common.Errors;

public abstract record AppError
{
    public sealed record Validation(IReadOnlyDictionary<string, string[]> Errors) : AppError;

    public sealed record NotFound(string Code, string Message) : AppError;
}

public static class AppErrors
{
    public static AppError Validation(string field, params string[] messages)
    {
        var errorMessages = messages
            .Where(static x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        return new AppError.Validation(new Dictionary<string, string[]>
        {
            [field] = errorMessages
        });
    }
}