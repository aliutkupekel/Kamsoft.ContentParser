using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Kamsoft.ContentParser.Tests.Endpoints;

public sealed class ParseContentEndpointTests
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ParseContentEndpointTests(
        WebApplicationFactory<Program> applicationFactory)
    {
        _client = applicationFactory.CreateClient();
    }

    [Fact]
    public async Task Post_ValidInternalJson_ReturnsSuccessfulResponse()
    {
        // Arrange
        const string internalJson =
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

        var request = new
        {
            type = "INTERNAL_JSON",
            content = Convert.ToBase64String(
                Encoding.UTF8.GetBytes(internalJson))
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/v1/parse-content",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var json = await ReadResponseAsync(response);
        var root = json.RootElement;

        Assert.Equal(
            "success",
            root.GetProperty("status").GetString());

        Assert.Equal(
            "INTERNAL_JSON",
            root.GetProperty("type").GetString());

        Assert.Equal(
            2,
            root.GetProperty("processedCount").GetInt32());

        Assert.Equal(
            2,
            root.GetProperty("data").GetArrayLength());

        Assert.Equal(
            0,
            root.GetProperty("errors").GetArrayLength());
    }

    [Fact]
    public async Task Post_ValidCsv_ReturnsSuccessfulResponse()
    {
        // Arrange
        const string csv =
            "name,age,city\n" +
            "Ali,25,Warsaw\n" +
            "Ayse,23,Krakow";

        var request = new
        {
            type = "CSV",
            content = Convert.ToBase64String(
                Encoding.UTF8.GetBytes(csv))
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/v1/parse-content",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var json = await ReadResponseAsync(response);
        var root = json.RootElement;
        var data = root.GetProperty("data");

        Assert.Equal(
            "success",
            root.GetProperty("status").GetString());

        Assert.Equal(
            "CSV",
            root.GetProperty("type").GetString());

        Assert.Equal(
            2,
            root.GetProperty("processedCount").GetInt32());

        Assert.Equal(
            "Ali",
            data[0].GetProperty("name").GetString());

        Assert.Equal(
            "25",
            data[0].GetProperty("age").GetString());

        Assert.Equal(
            "Warsaw",
            data[0].GetProperty("city").GetString());

        Assert.Equal(
            0,
            root.GetProperty("errors").GetArrayLength());
    }

    [Fact]
    public async Task Post_InvalidBase64_ReturnsBadRequest()
    {
        // Arrange
        var request = new
        {
            type = "CSV",
            content = "not-valid-base64!"
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/v1/parse-content",
            request);

        // Assert
        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);

        using var json = await ReadResponseAsync(response);
        var root = json.RootElement;

        var firstError = root
            .GetProperty("errors")
            .EnumerateArray()
            .First();

        Assert.Equal(
            "error",
            root.GetProperty("status").GetString());

        Assert.Equal(
            "INVALID_BASE64",
            firstError.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Post_UnsupportedContentType_ReturnsUnsupportedMediaType()
    {
        // Arrange
        const string requestBody =
            """
            {
              "type": "CSV",
              "content": "bmFtZSxhZ2UKQWxpLDI1"
            }
            """;

        using var content = new StringContent(
            requestBody,
            Encoding.UTF8,
            "text/plain");

        // Act
        var response = await _client.PostAsync(
            "/api/v1/parse-content",
            content);

        // Assert
        Assert.Equal(
            HttpStatusCode.UnsupportedMediaType,
            response.StatusCode);
    }

    [Fact]
    public async Task Post_MissingType_ReturnsBadRequest()
    {
        // Arrange
        var request = new
        {
            content = Convert.ToBase64String(
                Encoding.UTF8.GetBytes(
                    "name,age\nAli,25"))
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/v1/parse-content",
            request);

        // Assert
        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);

        using var json = await ReadResponseAsync(response);
        var root = json.RootElement;

        var firstError = root
            .GetProperty("errors")
            .EnumerateArray()
            .First();

        Assert.Equal(
            "error",
            root.GetProperty("status").GetString());

        Assert.Equal(
            "TYPE_REQUIRED",
            firstError.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Post_EmptyContent_ReturnsBadRequest()
    {
        // Arrange
        var request = new
        {
            type = "CSV",
            content = ""
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/v1/parse-content",
            request);

        // Assert
        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);

        using var json = await ReadResponseAsync(response);

        var firstError = json.RootElement
            .GetProperty("errors")
            .EnumerateArray()
            .First();

        Assert.Equal(
            "CONTENT_REQUIRED",
            firstError.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Post_InvalidInternalJson_ReturnsUnprocessableEntity()
    {
        // Arrange
        const string invalidJson =
            """{"name":"Ali","age":}""";

        var request = new
        {
            type = "INTERNAL_JSON",
            content = Convert.ToBase64String(
                Encoding.UTF8.GetBytes(invalidJson))
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/v1/parse-content",
            request);

        // Assert
        Assert.Equal(
            HttpStatusCode.UnprocessableEntity,
            response.StatusCode);

        using var json = await ReadResponseAsync(response);

        var firstError = json.RootElement
            .GetProperty("errors")
            .EnumerateArray()
            .First();

        Assert.Equal(
            "INVALID_INTERNAL_JSON",
            firstError.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Post_CsvWithIncorrectColumnCount_ReturnsUnprocessableEntity()
    {
        // Arrange
        const string invalidCsv =
            "name,age\n" +
            "Ali";

        var request = new
        {
            type = "CSV",
            content = Convert.ToBase64String(
                Encoding.UTF8.GetBytes(invalidCsv))
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/v1/parse-content",
            request);

        // Assert
        Assert.Equal(
            HttpStatusCode.UnprocessableEntity,
            response.StatusCode);

        using var json = await ReadResponseAsync(response);

        var firstError = json.RootElement
            .GetProperty("errors")
            .EnumerateArray()
            .First();

        Assert.Equal(
            "CSV_COLUMN_COUNT_MISMATCH",
            firstError.GetProperty("code").GetString());
    }

    private static async Task<JsonDocument> ReadResponseAsync(
        HttpResponseMessage response)
    {
        var responseBody =
            await response.Content.ReadAsStringAsync();

        return JsonDocument.Parse(responseBody);
    }
}