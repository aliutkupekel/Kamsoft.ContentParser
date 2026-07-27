using System.Text.Json;
using Kamsoft.ContentParser.Api.Domain;
using Kamsoft.ContentParser.Api.Exceptions;

namespace Kamsoft.ContentParser.Api.Parsers;

/// <summary>
/// Parses an internal JSON object or an array of JSON objects.
/// </summary>
public sealed class InternalJsonContentParser : IContentParser
{
    public ContentDataType SupportedType => ContentDataType.INTERNAL_JSON;

    public IReadOnlyList<Dictionary<string, object?>> Parse(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ContentProcessingException(
                code: "EMPTY_INTERNAL_JSON",
                message: "The decoded INTERNAL_JSON content cannot be empty.",
                statusCode: StatusCodes.Status422UnprocessableEntity);
        }

        try
        {
            using var document = JsonDocument.Parse(
                content,
                new JsonDocumentOptions
                {
                    AllowTrailingCommas = false,
                    CommentHandling = JsonCommentHandling.Disallow,
                    MaxDepth = 64
                });

            return document.RootElement.ValueKind switch
            {
                JsonValueKind.Object =>
                    new List<Dictionary<string, object?>>
                    {
                        ConvertObject(document.RootElement, "$")
                    },

                JsonValueKind.Array =>
                    ParseArray(document.RootElement),

                _ => throw new ContentProcessingException(
                    code: "INVALID_JSON_ROOT",
                    message:
                        "The INTERNAL_JSON root must be an object " +
                        "or an array of objects.",
                    statusCode: StatusCodes.Status422UnprocessableEntity)
            };
        }
        catch (JsonException exception)
        {
            throw new ContentProcessingException(
                code: "INVALID_INTERNAL_JSON",
                message: $"The decoded content is not valid JSON: {exception.Message}",
                statusCode: StatusCodes.Status422UnprocessableEntity,
                innerException: exception);
        }
    }

    private static IReadOnlyList<Dictionary<string, object?>> ParseArray(
        JsonElement arrayElement)
    {
        var result = new List<Dictionary<string, object?>>();
        var index = 0;

        foreach (var element in arrayElement.EnumerateArray())
        {
            if (element.ValueKind != JsonValueKind.Object)
            {
                throw new ContentProcessingException(
                    code: "JSON_ARRAY_ITEM_MUST_BE_OBJECT",
                    message:
                        $"The INTERNAL_JSON array item at index {index} " +
                        "must be a JSON object.",
                    statusCode: StatusCodes.Status422UnprocessableEntity);
            }

            result.Add(ConvertObject(element, $"$[{index}]"));
            index++;
        }

        return result;
    }

    private static Dictionary<string, object?> ConvertObject(
        JsonElement objectElement,
        string path)
    {
        var result = new Dictionary<string, object?>(
            StringComparer.Ordinal);

        foreach (var property in objectElement.EnumerateObject())
        {
            if (result.ContainsKey(property.Name))
            {
                throw new ContentProcessingException(
                    code: "JSON_DUPLICATE_PROPERTY",
                    message:
                        $"The JSON object at '{path}' contains the duplicate " +
                        $"property '{property.Name}'.",
                    statusCode: StatusCodes.Status422UnprocessableEntity);
            }

            result[property.Name] = ConvertElement(
                property.Value,
                $"{path}.{property.Name}");
        }

        return result;
    }

    private static object? ConvertElement(
        JsonElement element,
        string path)
    {
        return element.ValueKind switch
        {
            JsonValueKind.Object =>
                ConvertObject(element, path),

            JsonValueKind.Array =>
                ConvertArray(element, path),

            JsonValueKind.String =>
                element.GetString(),

            JsonValueKind.Number =>
                ConvertNumber(element),

            JsonValueKind.True =>
                true,

            JsonValueKind.False =>
                false,

            JsonValueKind.Null =>
                null,

            _ => throw new ContentProcessingException(
                code: "UNSUPPORTED_JSON_VALUE",
                message: $"Unsupported JSON value found at '{path}'.",
                statusCode: StatusCodes.Status422UnprocessableEntity)
        };
    }

    private static List<object?> ConvertArray(
        JsonElement arrayElement,
        string path)
    {
        var result = new List<object?>();
        var index = 0;

        foreach (var element in arrayElement.EnumerateArray())
        {
            result.Add(ConvertElement(element, $"{path}[{index}]"));
            index++;
        }

        return result;
    }

    private static object ConvertNumber(JsonElement numberElement)
    {
        if (numberElement.TryGetInt64(out var integerValue))
        {
            return integerValue;
        }

        if (numberElement.TryGetDecimal(out var decimalValue))
        {
            return decimalValue;
        }

        if (numberElement.TryGetDouble(out var doubleValue))
        {
            return doubleValue;
        }

        // Preserves extremely large numbers that cannot fit standard types.
        return numberElement.GetRawText();
    }
}