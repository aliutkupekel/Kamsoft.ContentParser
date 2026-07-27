namespace Kamsoft.ContentParser.Api.Exceptions;

/// <summary>
/// Represents a client-related error encountered while decoding or parsing content.
/// </summary>
public sealed class ContentProcessingException : Exception
{
    public ContentProcessingException(
        string code,
        string message,
        int statusCode,
        Exception? innerException = null)
        : base(message, innerException)
    {
        Code = code;
        StatusCode = statusCode;
    }

    public string Code { get; }

    public int StatusCode { get; }
}