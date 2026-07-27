namespace Kamsoft.ContentParser.Api.Services;

/// <summary>
/// Decodes encoded content into plain text.
/// </summary>
public interface IContentDecoder
{
    string Decode(string base64Content);
}