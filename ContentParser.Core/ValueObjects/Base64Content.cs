using System.Text;
using CSharpFunctionalExtensions;

namespace ContentParser.Core.ValueObjects;

public sealed record Base64Content
{
    private Base64Content(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static Result<Base64Content> Create(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return Result.Failure<Base64Content>("The content field cannot be empty.");

        var result = IsValidBase64(input);

        return result.IsFailure
            ? Result.Failure<Base64Content>(result.Error)
            : Result.Success(new Base64Content(result.Value));
    }

    private static Result<string> IsValidBase64(string input)
    {
        var buffer = new byte[input.Length];

        return !Convert.TryFromBase64String(input, buffer, out var bytesWritten)
            ? Result.Failure<string>("The content field must contain a valid Base64 string.")
            : Result.Success(Encoding.UTF8.GetString(buffer, 0, bytesWritten));
    }
}
