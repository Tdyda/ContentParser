using System.Text;
using ContentParser.Application.Common.Errors;
using CSharpFunctionalExtensions;

namespace ContentParser.Application.Features.ParseContent.Parsers;

internal static class ContentParserHelper
{
    internal static Result<List<List<string>>, AppError> ParseRecords(string content)
    {
        var records = new List<List<string>>();
        var currentRecord = new List<string>();
        var currentField = new StringBuilder();

        var insideQuotes = false;

        for (var i = 0; i < content.Length; i++)
        {
            var character = content[i];

            if (character == '"')
            {
                if (insideQuotes && i + 1 < content.Length && content[i + 1] == '"')
                {
                    currentField.Append('"');
                    i++;
                    continue;
                }

                insideQuotes = !insideQuotes;
                continue;
            }

            if (character == ',' && !insideQuotes)
            {
                currentRecord.Add(currentField.ToString());
                currentField.Clear();
                continue;
            }

            if ((character == '\n' || character == '\r') && !insideQuotes)
            {
                if (character == '\r' && i + 1 < content.Length && content[i + 1] == '\n') i++;

                currentRecord.Add(currentField.ToString());
                currentField.Clear();

                if (!IsEmptyRecord(currentRecord)) records.Add(currentRecord);

                currentRecord = [];
                continue;
            }

            currentField.Append(character);
        }

        if (insideQuotes) return AppErrors.Validation("content", "CSV contains an unclosed quoted field.");

        currentRecord.Add(currentField.ToString());

        if (!IsEmptyRecord(currentRecord)) records.Add(currentRecord);

        return records;
    }

    internal static UnitResult<AppError> ValidateHeaders(
        IReadOnlyList<string> headers)
    {
        if (headers.Count == 0)
            return UnitResult.Failure(
                AppErrors.Validation(
                    "content",
                    "CSV does not contain headers."));

        if (headers.Any(string.IsNullOrWhiteSpace))
            return UnitResult.Failure(
                AppErrors.Validation(
                    "content",
                    "CSV contains an empty column header."));

        if (headers
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count() != headers.Count)
            return UnitResult.Failure(
                AppErrors.Validation(
                    "content",
                    "CSV contains duplicate column headers."));

        return UnitResult.Success<AppError>();
    }

    private static bool IsEmptyRecord(
        IReadOnlyCollection<string> record)
    {
        return record.All(string.IsNullOrWhiteSpace);
    }
}
