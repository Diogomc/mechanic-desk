using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MechanicDesk.Exception;

public class MechanicDeskExceptionHandler : IExceptionHandler
{

    private readonly ILogger<MechanicDeskExceptionHandler> _logger;
    public MechanicDeskExceptionHandler(ILogger<MechanicDeskExceptionHandler> logger)
    {
        _logger = logger;
    }
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, System.Exception exception,
        CancellationToken cancellationToken)
    {
        var (stats, title) = exception switch
        {
            KeyNotFoundException =>
               (404, "Not Found"),

            InvalidOperationException =>
               (409, "Operation Conflict"),

            ArgumentException => 
               (400, "Bad Request"),

            UnauthorizedAccessException =>
               (401, "Unauthorized"),

            _ =>
                (500, "Internal Server Error")
        };

       if(stats == 500)
        {
            _logger.LogError(
                exception,
                "Unespected error occurred: {Message}",
                exception.Message);
        }
        else
        {
            _logger.LogWarning(
                "Exception handled [{Stats}]: {Message}",
                stats,
                exception.Message);
        }

        var problem = new ProblemDetails
        {
            Status = stats,
            Title = title,
            Detail = exception.Message,
            Instance = httpContext.Request.Path
        };

        httpContext.Response.ContentType = "application/problem+json";
        httpContext.Response.StatusCode = stats;

        await httpContext.Response.WriteAsJsonAsync(
            problem,
            cancellationToken);

        return true;
    }
}
