using System.Text;
using ContentParser.Application.Common.Errors;
using ContentParser.Application.Features.ParseContent;
using ContentParser.Core.Enums;

namespace ContentParser.Tests.Features.ParseContent;

public sealed class ParseContentHandlerTests
{
    private readonly ParseContentHandler _handler = new();

    [Fact]
    public void Handle_ReturnsParsedRows_WhenCsvIsValid()
    {
        var command = new ParseContentCommand(
            ContentType.Csv,
            ToBase64("""
                     id,name
                     1,Jan
                     2,Anna
                     """));

        var result = _handler.Handle(command);

        Assert.True(result.IsSuccess);
        Assert.Equal("success", result.Value.Status);
        Assert.Equal(2, result.Value.Count);
        Assert.Equal("Jan", result.Value.Data.ElementAt(0)["name"]);
        Assert.Equal("2", result.Value.Data.ElementAt(1)["id"]);
    }

    [Fact]
    public void Handle_ReturnsParsedRows_WhenInternalJsonIsValid()
    {
        var command = new ParseContentCommand(
            ContentType.InternalJson,
            ToBase64("""
                     [
                       { "id": "1", "name": "Jan" },
                       { "id": "2", "name": "Anna" }
                     ]
                     """));

        var result = _handler.Handle(command);

        Assert.True(result.IsSuccess);
        Assert.Equal("success", result.Value.Status);
        Assert.Equal(2, result.Value.Count);
        Assert.Equal("Anna", result.Value.Data.ElementAt(1)["name"]);
    }

    [Fact]
    public void Handle_ReturnsValidationError_WhenContentIsNotBase64()
    {
        var command = new ParseContentCommand(ContentType.Csv, "not-base64");

        var result = _handler.Handle(command);

        AssertValidationError(
            result.Error,
            "content",
            "The content field must contain a valid Base64 string.");
    }

    [Fact]
    public void Handle_ReturnsValidationError_WhenCsvDoesNotContainHeaders()
    {
        var command = new ParseContentCommand(ContentType.Csv, ToBase64(" "));

        var result = _handler.Handle(command);

        AssertValidationError(
            result.Error,
            "content",
            "CSV does not contain headers.");
    }

    [Fact]
    public void Handle_ReturnsValidationError_WhenCsvContainsDuplicateHeaders()
    {
        var command = new ParseContentCommand(
            ContentType.Csv,
            ToBase64("""
                     id,id
                     1,2
                     """));

        var result = _handler.Handle(command);

        AssertValidationError(
            result.Error,
            "content",
            "CSV contains duplicate column headers.");
    }

    [Fact]
    public void Handle_ReturnsValidationError_WhenCsvRowHasUnexpectedColumnCount()
    {
        var command = new ParseContentCommand(
            ContentType.Csv,
            ToBase64("""
                     id,name
                     1
                     """));

        var result = _handler.Handle(command);

        AssertValidationError(
            result.Error,
            "content",
            "Row 2 contains 1 columns, but 2 were expected.");
    }

    [Fact]
    public void Handle_ReturnsValidationError_WhenCsvContainsUnclosedQuotedField()
    {
        var command = new ParseContentCommand(
            ContentType.Csv,
            ToBase64("""
                     id,name
                     1,"Jan
                     """));

        var result = _handler.Handle(command);

        AssertValidationError(
            result.Error,
            "content",
            "CSV contains an unclosed quoted field.");
    }

    [Fact]
    public void Handle_ReturnsValidationError_WhenInternalJsonIsMalformed()
    {
        var command = new ParseContentCommand(ContentType.InternalJson, ToBase64("[ { ]"));

        var result = _handler.Handle(command);

        AssertValidationError(
            result.Error,
            "content",
            "The decoded content field must contain valid INTERNAL_JSON.");
    }

    [Fact]
    public void Handle_ReturnsValidationError_WhenInternalJsonContainsNonStringValues()
    {
        var command = new ParseContentCommand(ContentType.InternalJson, ToBase64("""[{ "id": 1 }]"""));

        var result = _handler.Handle(command);

        AssertValidationError(
            result.Error,
            "content",
            "The decoded content field must contain valid INTERNAL_JSON.");
    }

    [Fact]
    public void Handle_ReturnsValidationError_WhenContentExceedsBase64LengthLimit()
    {
        var command = new ParseContentCommand(
            ContentType.Csv,
            new string('A', ParseContentLimits.MaxBase64ContentLength + 1));

        var result = _handler.Handle(command);

        AssertValidationError(
            result.Error,
            "content",
            $"The content field exceeds the maximum Base64 length of {ParseContentLimits.MaxBase64ContentLength} characters.");
    }

    [Fact]
    public void Handle_ReturnsValidationError_WhenContentTypeIsUnsupported()
    {
        var command = new ParseContentCommand((ContentType)999, ToBase64("id\n1"));

        var result = _handler.Handle(command);

        AssertValidationError(
            result.Error,
            "type",
            "Unsupported content type.");
    }

    private static string ToBase64(string value)
    {
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(value));
    }

    private static void AssertValidationError(AppError error, string field, string message)
    {
        var validation = Assert.IsType<AppError.Validation>(error);
        var fieldErrors = Assert.Contains(field, validation.Errors);
        Assert.Contains(message, fieldErrors);
    }
}
