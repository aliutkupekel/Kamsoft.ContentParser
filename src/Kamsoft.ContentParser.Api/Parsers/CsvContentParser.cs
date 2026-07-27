using System.Text;
using Kamsoft.ContentParser.Api.Domain;
using Kamsoft.ContentParser.Api.Exceptions;

namespace Kamsoft.ContentParser.Api.Parsers;

/// <summary>
/// Parses CSV content whose first non-empty row contains column headers.
/// </summary>
public sealed class CsvContentParser : IContentParser
{
    public ContentDataType SupportedType => ContentDataType.CSV;

    public IReadOnlyList<Dictionary<string, object?>> Parse(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ContentProcessingException(
                code: "EMPTY_CSV",
                message: "The decoded CSV content cannot be empty.",
                statusCode: StatusCodes.Status422UnprocessableEntity);
        }

        var rows = ReadRows(content)
            .Where(row => row.Any(value => !string.IsNullOrWhiteSpace(value)))
            .ToList();

        if (rows.Count == 0)
        {
            throw new ContentProcessingException(
                code: "EMPTY_CSV",
                message: "The decoded CSV content does not contain any data.",
                statusCode: StatusCodes.Status422UnprocessableEntity);
        }

        var headers = rows[0]
            .Select(header => header.TrimStart('\uFEFF').Trim())
            .ToArray();

        ValidateHeaders(headers);

        var parsedData = new List<Dictionary<string, object?>>();

        for (var rowIndex = 1; rowIndex < rows.Count; rowIndex++)
        {
            var row = rows[rowIndex];

            if (row.Count != headers.Length)
            {
                throw new ContentProcessingException(
                    code: "CSV_COLUMN_COUNT_MISMATCH",
                    message:
                        $"CSV data row {rowIndex} contains {row.Count} values, " +
                        $"but {headers.Length} values were expected.",
                    statusCode: StatusCodes.Status422UnprocessableEntity);
            }

            var parsedRow = new Dictionary<string, object?>(
                StringComparer.OrdinalIgnoreCase);

            for (var columnIndex = 0; columnIndex < headers.Length; columnIndex++)
            {
                parsedRow[headers[columnIndex]] = row[columnIndex];
            }

            parsedData.Add(parsedRow);
        }

        return parsedData;
    }

    private static void ValidateHeaders(IReadOnlyList<string> headers)
    {
        if (headers.Count == 0)
        {
            throw new ContentProcessingException(
                code: "CSV_HEADER_REQUIRED",
                message: "The CSV content must contain a header row.",
                statusCode: StatusCodes.Status422UnprocessableEntity);
        }

        for (var index = 0; index < headers.Count; index++)
        {
            if (string.IsNullOrWhiteSpace(headers[index]))
            {
                throw new ContentProcessingException(
                    code: "CSV_EMPTY_HEADER",
                    message: $"CSV header at column {index + 1} cannot be empty.",
                    statusCode: StatusCodes.Status422UnprocessableEntity);
            }
        }

        var duplicateHeader = headers
            .GroupBy(header => header, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(group => group.Count() > 1);

        if (duplicateHeader is not null)
        {
            throw new ContentProcessingException(
                code: "CSV_DUPLICATE_HEADER",
                message:
                    $"The CSV header '{duplicateHeader.Key}' occurs more than once.",
                statusCode: StatusCodes.Status422UnprocessableEntity);
        }
    }

    private static List<List<string>> ReadRows(string content)
    {
        var rows = new List<List<string>>();
        var currentRow = new List<string>();
        var currentField = new StringBuilder();

        var state = CsvParserState.StartField;

        for (var index = 0; index < content.Length; index++)
        {
            var character = content[index];

            switch (state)
            {
                case CsvParserState.StartField:
                    if (character == '"')
                    {
                        state = CsvParserState.InQuotedField;
                    }
                    else if (character == ',')
                    {
                        currentRow.Add(string.Empty);
                    }
                    else if (IsLineBreak(character))
                    {
                        currentRow.Add(string.Empty);
                        rows.Add(currentRow);
                        currentRow = new List<string>();

                        SkipLineFeedAfterCarriageReturn(
                            content,
                            character,
                            ref index);
                    }
                    else
                    {
                        currentField.Append(character);
                        state = CsvParserState.InUnquotedField;
                    }

                    break;

                case CsvParserState.InUnquotedField:
                    if (character == ',')
                    {
                        AddCurrentField(currentRow, currentField);
                        state = CsvParserState.StartField;
                    }
                    else if (IsLineBreak(character))
                    {
                        AddCurrentField(currentRow, currentField);
                        rows.Add(currentRow);
                        currentRow = new List<string>();
                        state = CsvParserState.StartField;

                        SkipLineFeedAfterCarriageReturn(
                            content,
                            character,
                            ref index);
                    }
                    else if (character == '"')
                    {
                        throw CreateInvalidCsvException(
                            $"Unexpected quote at character {index + 1}.");
                    }
                    else
                    {
                        currentField.Append(character);
                    }

                    break;

                case CsvParserState.InQuotedField:
                    if (character == '"')
                    {
                        var isEscapedQuote =
                            index + 1 < content.Length &&
                            content[index + 1] == '"';

                        if (isEscapedQuote)
                        {
                            currentField.Append('"');
                            index++;
                        }
                        else
                        {
                            state = CsvParserState.AfterQuotedField;
                        }
                    }
                    else
                    {
                        currentField.Append(character);
                    }

                    break;

                case CsvParserState.AfterQuotedField:
                    if (character == ',')
                    {
                        AddCurrentField(currentRow, currentField);
                        state = CsvParserState.StartField;
                    }
                    else if (IsLineBreak(character))
                    {
                        AddCurrentField(currentRow, currentField);
                        rows.Add(currentRow);
                        currentRow = new List<string>();
                        state = CsvParserState.StartField;

                        SkipLineFeedAfterCarriageReturn(
                            content,
                            character,
                            ref index);
                    }
                    else if (character is ' ' or '\t')
                    {
                        // Whitespace after a quoted value is ignored.
                    }
                    else
                    {
                        throw CreateInvalidCsvException(
                            $"Unexpected character after a quoted value " +
                            $"at character {index + 1}.");
                    }

                    break;

                default:
                    throw new InvalidOperationException(
                        "Unknown CSV parser state.");
            }
        }

        if (state == CsvParserState.InQuotedField)
        {
            throw CreateInvalidCsvException(
                "A quoted CSV value was not closed.");
        }

        if (state == CsvParserState.StartField)
        {
            if (currentRow.Count > 0)
            {
                currentRow.Add(string.Empty);
                rows.Add(currentRow);
            }
        }
        else
        {
            AddCurrentField(currentRow, currentField);
            rows.Add(currentRow);
        }

        return rows;
    }

    private static void AddCurrentField(
        ICollection<string> currentRow,
        StringBuilder currentField)
    {
        currentRow.Add(currentField.ToString());
        currentField.Clear();
    }

    private static bool IsLineBreak(char character)
    {
        return character is '\r' or '\n';
    }

    private static void SkipLineFeedAfterCarriageReturn(
        string content,
        char currentCharacter,
        ref int index)
    {
        if (currentCharacter == '\r' &&
            index + 1 < content.Length &&
            content[index + 1] == '\n')
        {
            index++;
        }
    }

    private static ContentProcessingException CreateInvalidCsvException(
        string message)
    {
        return new ContentProcessingException(
            code: "INVALID_CSV",
            message: message,
            statusCode: StatusCodes.Status422UnprocessableEntity);
    }

    private enum CsvParserState
    {
        StartField,
        InUnquotedField,
        InQuotedField,
        AfterQuotedField
    }
}