using System.Text.Json;
using System.Text.Json.Serialization;
using Kamsoft.ContentParser.Api.Endpoints;
using Kamsoft.ContentParser.Api.Exceptions;
using Kamsoft.ContentParser.Api.Parsers;
using Kamsoft.ContentParser.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// OpenAPI / Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Global error handling
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Application services
builder.Services.AddSingleton<IContentDecoder, Base64ContentDecoder>();

builder.Services.AddSingleton<IContentParser, CsvContentParser>();
builder.Services.AddSingleton<IContentParser, InternalJsonContentParser>();

builder.Services.AddSingleton<IContentParserFactory, ContentParserFactory>();

builder.Services.AddSingleton<
    IContentProcessingService,
    ContentProcessingService>();

// JSON serialization configuration
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy =
        JsonNamingPolicy.CamelCase;

    options.SerializerOptions.Converters.Add(
        new JsonStringEnumConverter(
            namingPolicy: null,
            allowIntegerValues: false));
});

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        service = "Kamsoft Content Parser API",
        status = "running"
    });
})
.WithName("GetServiceStatus")
.WithTags("System");

app.MapParseContentEndpoint();

app.Run();

// Required for integration tests.
public partial class Program;