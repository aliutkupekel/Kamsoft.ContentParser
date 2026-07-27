using Kamsoft.ContentParser.Api.Domain;

namespace Kamsoft.ContentParser.Api.Parsers;

/// <summary>
/// Defines a parser for one supported content format.
/// </summary>
public interface IContentParser
{
    ContentDataType SupportedType { get; }

    IReadOnlyList<Dictionary<string, object?>> Parse(string content);
}