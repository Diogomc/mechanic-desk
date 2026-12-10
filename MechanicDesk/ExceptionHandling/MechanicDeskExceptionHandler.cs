using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MechanicDesk.ExceptionHandling;

public class MechanicDeskExceptionHandler : IExceptionHandler
{

    private readonly ILogger<MechanicDeskExceptionHandler> _logger;
    public MechanicDeskExceptionHandler(ILogger<MechanicDeskExceptionHandler> logger)
    {
        _logger = logger;
    }
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception,
        CancellationToken cancellationToken)
    {
        var (status, title, detail) = exception switch
        {
            KeyNotFoundException => (404, "Not Found", exception.Message),

            InvalidOperationException => (409, "Conflict", exception.Message),

            ArgumentException => (400, "Bad Request", exception.Message),

            DbUpdateException => (409, "Conflict", "The operation conflicts with related data."),

            UsernameTakenException => (409, "Conflict", exception.Message),

            UnauthorizedAccessException => (401, "Unauthorized", "Incorrect username or password."),

            _ => (500, "Internal Server Error", "An unexpected error occurred.")
        };

       if(status == 500)
        {
            _logger.LogError(
                exception,
                "Unexpected error occurred: {Message}",
                exception.Message);
        }
        else
        {
            _logger.LogWarning(
                "Exception handled [{Status}]: {Message}",
                status,
                exception.Message);
        }

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        httpContext.Response.ContentType = "application/problem+json";
        httpContext.Response.StatusCode = status;

        await httpContext.Response.WriteAsJsonAsync(
            problem,
            cancellationToken);

        return true;
    }
}
