using Microsoft.AspNetCore.Diagnostics;
using Sweeping.Application.Exceptions;

namespace Sweeping.API.Exceptions;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        var traceId = context.TraceIdentifier;

        if (exception is AppValidationException validationException)
        {
            _logger.LogWarning("Invalid request. TraceId: {TraceId}", traceId);

            var validationResult = Results.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Invalid request",
                detail: validationException.Message,
                extensions: new Dictionary<string, object?>
                {
                    ["traceId"] = traceId
                });

            await validationResult.ExecuteAsync(context);

            return true;
        }

        _logger.LogError(exception, "An error occurred while processing the request. TraceId: {TraceId}", traceId);

        var errorResult = Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "An error occurred",
            detail: "The request could not be processed.",
            extensions: new Dictionary<string, object?>
            {
                ["traceId"] = traceId
            });

        await errorResult.ExecuteAsync(context);

        return true;
    }
}