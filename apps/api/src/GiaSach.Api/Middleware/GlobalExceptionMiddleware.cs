using System.Diagnostics;
using System.Net;
using System.Text.Json;
using GiaSach.Application.Common.Exceptions;
using GiaSach.Application.Common.Models;

namespace GiaSach.Api.Middleware;

public sealed class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationAppException exception)
        {
            await WriteErrorAsync(context, HttpStatusCode.BadRequest, exception.Errors, "Validation failed.");
        }
        catch (UnauthorizedAccessException)
        {
            await WriteErrorAsync(context, HttpStatusCode.Unauthorized, ["Unauthorized."], "Unauthorized.");
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);
            await WriteErrorAsync(context, HttpStatusCode.InternalServerError, ["An unexpected error occurred."], "Server error.");
        }
    }

    private static async Task WriteErrorAsync(HttpContext context, HttpStatusCode statusCode, IEnumerable<string> errors, string message)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = ApiResponse.Fail(errors, message, Activity.Current?.Id ?? context.TraceIdentifier);
        await context.Response.WriteAsync(JsonSerializer.Serialize(response, new JsonSerializerOptions(JsonSerializerDefaults.Web)));
    }
}
