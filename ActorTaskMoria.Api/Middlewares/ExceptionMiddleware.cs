using ActorTaskMoria.Api.Models;
using System.Net;
using System.Text.Json;

namespace ActorTaskMoria.Api.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(httpContext, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var response = new ApiResponse<object>
        {
            IsSuccess = false,
            StatusCode = (int)HttpStatusCode.BadRequest,
            Errors = new()
                {
                    new ApiError
                    {
                        Code = "Exception",
                        Message = exception.Message // only message, no stack trace
                    }
                }
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = response.StatusCode;

        var result = JsonSerializer.Serialize(response);
        return context.Response.WriteAsync(result);
    }
}
