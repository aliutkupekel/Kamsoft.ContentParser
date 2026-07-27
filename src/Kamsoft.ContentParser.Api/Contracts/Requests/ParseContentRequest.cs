using Kamsoft.ContentParser.Api.Domain;

namespace Kamsoft.ContentParser.Api.Contracts.Requests;

/// <summary>
/// Represents the request accepted by the content parsing endpoint.
/// </summary>
public sealed record ParseContentRequest
{
    public ContentDataType? Type { get; init; }

    public string? Content { get; init; }
}