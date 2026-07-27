using Kamsoft.ContentParser.Api.Exceptions;
using Kamsoft.ContentParser.Api.Parsers;

namespace Kamsoft.ContentParser.Tests.Parsers;

public sealed class CsvContentParserTests
{
    private readonly CsvContentParser _parser = new();

    [Fact]
    public void Parse_ValidCsv_ReturnsCollectionOfObjects()
    {
        // Arrange
        const string csv =
            "name,age,city\n" +
            "Ali,25,Warsaw\n" +
            "Ayse,23,Krakow";

        // Act
        var result = _parser.Parse(csv);

        // Assert
        Assert.Equal(2, result.Count);

        Assert.Equal("Ali", result[0]["name"]);
        Assert.Equal("25", result[0]["age"]);
        Assert.Equal("Warsaw", result[0]["city"]);

        Assert.Equal("Ayse", result[1]["name"]);
        Assert.Equal("23", result[1]["age"]);
        Assert.Equal("Krakow", result[1]["city"]);
    }

    [Fact]
    public void Parse_QuotedComma_PreservesCommaInsideValue()
    {
        // Arrange
        const string csv =
            "name,description\n" +
            "Ali,\"Developer, gamer and student\"";

        // Act
        var result = _parser.Parse(csv);

        // Assert
        Assert.Single(result);

        Assert.Equal(
            "Developer, gamer and student",
            result[0]["description"]);
    }

    [Fact]
    public void Parse_IncorrectColumnCount_ThrowsContentProcessingException()
    {
        // Arrange
        const string csv =
            "name,age\n" +
            "Ali";

        // Act
        var exception = Assert.Throws<ContentProcessingException>(
            () => _parser.Parse(csv));

        // Assert
        Assert.Equal("CSV_COLUMN_COUNT_MISMATCH", exception.Code);
        Assert.Equal(422, exception.StatusCode);
    }
}