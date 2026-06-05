using System.Net;
using System.Text.Json;
using TaskListApi.Application.Exceptions;

namespace TaskListApi.WebApi.Middleware;

public class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    private static readonly JsonSerializerOptions JsonOptions =
        new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception for {Method} {Path}",
                context.Request.Method, context.Request.Path);

            await WriteErrorAsync(context, ex);
        }
    }

    private static Task WriteErrorAsync(HttpContext context, Exception ex)
    {
        var (statusCode, message) = ex switch
        {
            NotFoundException e    => (HttpStatusCode.NotFound, e.Message),
            ForbiddenException e   => (HttpStatusCode.Forbidden, e.Message),
            Application.Exceptions.ValidationException e => (HttpStatusCode.UnprocessableEntity, e.Message),
            _                      => (HttpStatusCode.InternalServerError, "An unexpected error occurred.")
        };

        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        var body = JsonSerializer.Serialize(
            new { error = message },
            JsonOptions);

        return context.Response.WriteAsync(body);
    }
}
