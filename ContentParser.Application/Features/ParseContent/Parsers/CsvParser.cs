using ContentParser.Application.Common.Errors;
using CSharpFunctionalExtensions;

namespace ContentParser.Application.Features.ParseContent.Parsers;

internal sealed class CsvParser
{
    internal static Result<List<IReadOnlyDictionary<string, string>>, AppError> Parse(string content)
    {
        var parseRecordsResult = ContentParserHelper.ParseRecords(content);
        if (parseRecordsResult.IsFailure)
            return Result.Failure<List<IReadOnlyDictionary<string, string>>, AppError>(parseRecordsResult.Error);

        var records = parseRecordsResult.Value;

        if (records.Count == 0) return AppErrors.Validation("content", "CSV does not contain headers.");

        var headers = records[0]; // Assumption: the first CSV line contains headers.

        if (records.Count - 1 > ParseContentLimits.MaxParsedItems)
            return AppErrors.Validation("content",
                $"CSV exceeds the maximum number of data rows: {ParseContentLimits.MaxParsedItems}.");

        var headerValidationResult = ContentParserHelper.ValidateHeaders(headers);

        if (headerValidationResult.IsFailure)
            return Result.Failure<List<IReadOnlyDictionary<string, string>>, AppError>(headerValidationResult.Error);

        var result = new List<IReadOnlyDictionary<string, string>>();

        for (var rowIndex = 1; rowIndex < records.Count; rowIndex++)
        {
            var values = records[rowIndex];

            if (values.Count != headers.Count)
                return AppErrors.Validation("content",
                    $"Row {rowIndex + 1} contains {values.Count} columns, but {headers.Count} were expected.");

            var row = new Dictionary<string, string>(headers.Count, StringComparer.OrdinalIgnoreCase);

            for (var columnIndex = 0; columnIndex < headers.Count; columnIndex++)
                row[headers[columnIndex]] = values[columnIndex];

            result.Add(row);
        }

        return result;
    }   
}
