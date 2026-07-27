namespace Kamsoft.ContentParser.Api.Contracts.Responses;

/// <summary>
/// Represents the standardized response returned by the parser endpoint.
/// </summary>
public sealed record ParseContentResponse(
    string Status,
    string? Type,
    int ProcessedCount,
    IReadOnlyList<Dictionary<string, object?>> Data,
    IReadOnlyList<ApiError> Errors
);