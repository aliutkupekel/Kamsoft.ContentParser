using Kamsoft.ContentParser.Api.Contracts.Requests;
using Kamsoft.ContentParser.Api.Contracts.Responses;
using Kamsoft.ContentParser.Api.Exceptions;

namespace Kamsoft.ContentParser.Api.Services;

/// <summary>
/// Handles the complete content processing workflow.
/// </summary>
public sealed class ContentProcessingService : IContentProcessingService
{
    private readonly IContentDecoder _contentDecoder;
    private readonly IContentParserFactory _parserFactory;

    public ContentProcessingService(
        IContentDecoder contentDecoder,
        IContentParserFactory parserFactory)
    {
        _contentDecoder = contentDecoder;
        _parserFactory = parserFactory;
    }

    public ParseContentResponse Process(ParseContentRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Type is null)
        {
            throw new ContentProcessingException(
                code: "TYPE_REQUIRED",
                message: "The type field is required.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var decodedContent = _contentDecoder.Decode(
            request.Content ?? string.Empty);

        var parser = _parserFactory.GetParser(request.Type.Value);

        var parsedData = parser.Parse(decodedContent);

        return new ParseContentResponse(
            Status: "success",
            Type: request.Type.Value.ToString(),
            ProcessedCount: parsedData.Count,
            Data: parsedData,
            Errors: Array.Empty<ApiError>());
    }
}