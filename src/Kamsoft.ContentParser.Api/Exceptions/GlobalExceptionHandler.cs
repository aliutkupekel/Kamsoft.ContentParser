using Microsoft.AspNetCore.Diagnostics;
using Kamsoft.ContentParser.Api.Contracts.Responses;

namespace Kamsoft.ContentParser.Api.Exceptions;

/// <summary>
/// Converts application exceptions into standardized JSON responses.
/// </summary>
public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var error = MapException(exception);

        httpContext.Response.StatusCode = error.StatusCode;
        httpContext.Response.ContentType = "application/json";

        var response = new ParseContentResponse(
            Status: "error",
            Type: null,
            ProcessedCount: 0,
            Data: Array.Empty<Dictionary<string, object?>>(),
            Errors:
            [
                new ApiError(
                    Code: error.Code,
                    Message: error.Message)
            ]);

        if (error.StatusCode >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(
                exception,
                "An unexpected error occurred while processing the request.");
        }
        else
        {
            _logger.LogWarning(
                "Request processing failed with code {ErrorCode}: {Message}",
                error.Code,
                error.Message);
        }

        await httpContext.Response.WriteAsJsonAsync(
            response,
            cancellationToken: cancellationToken);

        return true;
    }

    private static ErrorDetails MapException(Exception exception)
    {
        return exception switch
        {
            ContentProcessingException processingException =>
                new ErrorDetails(
                    processingException.StatusCode,
                    processingException.Code,
                    processingException.Message),

            BadHttpRequestException =>
                new ErrorDetails(
                    StatusCodes.Status400BadRequest,
                    "INVALID_REQUEST_BODY",
                    "The request body must be valid JSON and match the expected schema."),

            ArgumentNullException =>
                new ErrorDetails(
                    StatusCodes.Status400BadRequest,
                    "REQUEST_BODY_REQUIRED",
                    "A request body is required."),

            _ =>
                new ErrorDetails(
                    StatusCodes.Status500InternalServerError,
                    "INTERNAL_SERVER_ERROR",
                    "An unexpected server error occurred.")
        };
    }

    private sealed record ErrorDetails(
        int StatusCode,
        string Code,
        string Message);
}