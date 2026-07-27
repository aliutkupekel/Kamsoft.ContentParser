using Kamsoft.ContentParser.Api.Domain;
using Kamsoft.ContentParser.Api.Parsers;

namespace Kamsoft.ContentParser.Api.Services;

/// <summary>
/// Resolves the correct parser for the requested content type.
/// </summary>
public interface IContentParserFactory
{
    IContentParser GetParser(ContentDataType contentType);
}