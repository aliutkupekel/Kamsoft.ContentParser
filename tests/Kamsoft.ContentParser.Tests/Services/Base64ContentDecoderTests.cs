using System.Text;
using Kamsoft.ContentParser.Api.Exceptions;
using Kamsoft.ContentParser.Api.Services;

namespace Kamsoft.ContentParser.Tests.Services;

public sealed class Base64ContentDecoderTests
{
    private readonly Base64ContentDecoder _decoder = new();

    [Fact]
    public void Decode_ValidBase64_ReturnsDecodedUtf8Text()
    {
        // Arrange
        const string expectedText = "Hello, Kamsoft!";
        var base64Content = Convert.ToBase64String(
            Encoding.UTF8.GetBytes(expectedText));

        // Act
        var result = _decoder.Decode(base64Content);

        // Assert
        Assert.Equal(expectedText, result);
    }

    [Fact]
    public void Decode_InvalidBase64_ThrowsContentProcessingException()
    {
        // Act
        var exception = Assert.Throws<ContentProcessingException>(
            () => _decoder.Decode("invalid-base64!"));

        // Assert
        Assert.Equal("INVALID_BASE64", exception.Code);
        Assert.Equal(400, exception.StatusCode);
    }

    [Fact]
    public void Decode_EmptyContent_ThrowsContentProcessingException()
    {
        // Act
        var exception = Assert.Throws<ContentProcessingException>(
            () => _decoder.Decode("   "));

        // Assert
        Assert.Equal("CONTENT_REQUIRED", exception.Code);
        Assert.Equal(400, exception.StatusCode);
    }
}