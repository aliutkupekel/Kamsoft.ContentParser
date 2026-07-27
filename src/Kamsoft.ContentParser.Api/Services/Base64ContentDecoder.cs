using System.Text;
using Kamsoft.ContentParser.Api.Exceptions;

namespace Kamsoft.ContentParser.Api.Services;

/// <summary>
/// Decodes Base64-encoded content as UTF-8 text.
/// </summary>
public sealed class Base64ContentDecoder : IContentDecoder
{
    private static readonly UTF8Encoding StrictUtf8Encoding =
        new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    public string Decode(string base64Content)
    {
        if (string.IsNullOrWhiteSpace(base64Content))
        {
            throw new ContentProcessingException(
                code: "CONTENT_REQUIRED",
                message: "The content field is required.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        byte[] decodedBytes;

        try
        {
            decodedBytes = Convert.FromBase64String(base64Content.Trim());
        }
        catch (FormatException exception)
        {
            throw new ContentProcessingException(
                code: "INVALID_BASE64",
                message: "The content field must contain a valid Base64 string.",
                statusCode: StatusCodes.Status400BadRequest,
                innerException: exception);
        }

        try
        {
            return StrictUtf8Encoding.GetString(decodedBytes);
        }
        catch (DecoderFallbackException exception)
        {
            throw new ContentProcessingException(
                code: "INVALID_TEXT_ENCODING",
                message: "The decoded content is not valid UTF-8 text.",
                statusCode: StatusCodes.Status422UnprocessableEntity,
                innerException: exception);
        }
    }
}