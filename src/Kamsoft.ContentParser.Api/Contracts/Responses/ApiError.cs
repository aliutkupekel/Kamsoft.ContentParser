namespace Kamsoft.ContentParser.Api.Contracts.Responses;

/// <summary>
/// Represents a validation or parsing error returned by the API.
/// </summary>
public sealed record ApiError(
    string Code,
    string Message
);