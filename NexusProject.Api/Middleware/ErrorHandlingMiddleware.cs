using NexusProject.Logic.Exceptions;
using System.Net;

namespace NexusProject.Api.Middleware;


public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (GlobalException ex)
        {
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            await WriteError(context, ex.Message);
        }
        catch (NotFoundException ex)
        {
            context.Response.StatusCode = (int)HttpStatusCode.NotFound;
            await WriteError(context, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred");
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            await WriteError(context, "500, Inner error");
        }
    }

    private static Task WriteError(HttpContext context, string message)
    {
        context.Response.ContentType = "application/json";
        return context.Response.WriteAsJsonAsync(new { message });
    }
}
