using Kamsoft.ContentParser.Api.Exceptions;
using Kamsoft.ContentParser.Api.Parsers;

namespace Kamsoft.ContentParser.Tests.Parsers;

public sealed class InternalJsonContentParserTests
{
    private readonly InternalJsonContentParser _parser = new();

    [Fact]
    public void Parse_ArrayOfObjects_ReturnsCollectionOfObjects()
    {
        // Arrange
        const string json =
            """
            [
              {
                "name": "Ali",
                "age": 25
              },
              {
                "name": "Ayse",
                "age": 23
              }
            ]
            """;

        // Act
        var result = _parser.Parse(json);

        // Assert
        Assert.Equal(2, result.Count);

        Assert.Equal("Ali", result[0]["name"]);
        Assert.Equal(25L, result[0]["age"]);

        Assert.Equal("Ayse", result[1]["name"]);
        Assert.Equal(23L, result[1]["age"]);
    }

    [Fact]
    public void Parse_InvalidJson_ThrowsContentProcessingException()
    {
        // Arrange
        const string invalidJson = """{"name":"Ali","age":}""";

        // Act
        var exception = Assert.Throws<ContentProcessingException>(
            () => _parser.Parse(invalidJson));

        // Assert
        Assert.Equal("INVALID_INTERNAL_JSON", exception.Code);
        Assert.Equal(422, exception.StatusCode);
    }

    [Fact]
    public void Parse_PrimitiveRoot_ThrowsContentProcessingException()
    {
        // Arrange
        const string json = "\"just a string\"";

        // Act
        var exception = Assert.Throws<ContentProcessingException>(
            () => _parser.Parse(json));

        // Assert
        Assert.Equal("INVALID_JSON_ROOT", exception.Code);
        Assert.Equal(422, exception.StatusCode);
    }
}