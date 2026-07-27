using Kamsoft.ContentParser.Api.Contracts.Requests;
using Kamsoft.ContentParser.Api.Contracts.Responses;
using Kamsoft.ContentParser.Api.Services;

namespace Kamsoft.ContentParser.Api.Endpoints;

/// <summary>
/// Defines the content parsing API endpoint.
/// </summary>
public static class ParseContentEndpoint
{
    public static IEndpointRouteBuilder MapParseContentEndpoint(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost(
            "/api/v1/parse-content",
            (
                ParseContentRequest request,
                IContentProcessingService processingService) =>
            {
                var response = processingService.Process(request);

                return Results.Ok(response);
            })
            .Accepts<ParseContentRequest>("application/json")
            .Produces<ParseContentResponse>(
                StatusCodes.Status200OK,
                "application/json")
            .Produces<ParseContentResponse>(
                StatusCodes.Status400BadRequest,
                "application/json")
            .Produces<ParseContentResponse>(
                StatusCodes.Status422UnprocessableEntity,
                "application/json")
            .Produces<ParseContentResponse>(
                StatusCodes.Status415UnsupportedMediaType,
                "application/json")
            .Produces<ParseContentResponse>(
                StatusCodes.Status500InternalServerError,
                "application/json")
            .WithName("ParseContent")
            .WithTags("Content Parser")
            .WithSummary("Decodes and parses Base64-encoded CSV or JSON content")
            .WithDescription(
                "Accepts Base64-encoded CSV or INTERNAL_JSON content " +
                "and returns the parsed data in a standardized structure.");

        return endpoints;
    }
}