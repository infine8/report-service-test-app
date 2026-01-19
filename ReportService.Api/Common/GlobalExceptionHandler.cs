using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ReportService.Api.Common;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment env) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (statusCode, title, details) = exception switch
        {
            OperationCanceledException => (StatusCodes.Status499ClientClosedRequest, "Request was canceled", null),
            ValidationException => (StatusCodes.Status400BadRequest, exception.Message, null),
            _ => (
                StatusCodes.Status500InternalServerError,
                env.IsProduction() ? "An unexpected error has occurred" : exception.Message,
                env.IsProduction() ? null : exception.StackTrace
                )
        };

        if (cancellationToken.IsCancellationRequested)
        {
            statusCode = StatusCodes.Status499ClientClosedRequest;
            title = "Request was canceled";
        }

        httpContext.Response.StatusCode = statusCode;

        if (statusCode >= 500)
        {
            logger.LogError(exception, "An error occurred: {Message}", exception.Message);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = details
        };

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}