using Kamsoft.ContentParser.Api.Domain;
using Kamsoft.ContentParser.Api.Exceptions;
using Kamsoft.ContentParser.Api.Parsers;

namespace Kamsoft.ContentParser.Api.Services;

/// <summary>
/// Selects a registered parser according to its supported content type.
/// </summary>
public sealed class ContentParserFactory : IContentParserFactory
{
    private readonly IReadOnlyDictionary<ContentDataType, IContentParser> _parsers;

    public ContentParserFactory(IEnumerable<IContentParser> parsers)
    {
        _parsers = parsers.ToDictionary(
            parser => parser.SupportedType,
            parser => parser);
    }

    public IContentParser GetParser(ContentDataType contentType)
    {
        if (_parsers.TryGetValue(contentType, out var parser))
        {
            return parser;
        }

        throw new ContentProcessingException(
            code: "UNSUPPORTED_CONTENT_TYPE",
            message: $"The content type '{contentType}' is not supported.",
            statusCode: StatusCodes.Status400BadRequest);
    }
}