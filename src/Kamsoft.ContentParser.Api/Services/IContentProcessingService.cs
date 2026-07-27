using Kamsoft.ContentParser.Api.Contracts.Requests;
using Kamsoft.ContentParser.Api.Contracts.Responses;

namespace Kamsoft.ContentParser.Api.Services;

/// <summary>
/// Coordinates validation, decoding and parsing of incoming content.
/// </summary>
public interface IContentProcessingService
{
    ParseContentResponse Process(ParseContentRequest request);
}