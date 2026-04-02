using System.Text.Json;
using FluentValidation;
using FreelanceAze_Backend.Application.Common.Responses;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FreelanceAze_Backend.Api.Middlewares;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public GlobalExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        ILogger<GlobalExceptionMiddleware> logger,
        IHostEnvironment environment)
    {
        try
        {
            await _next(context);
        }
        catch (UnauthorizedAccessException ex)
        {
            logger.LogWarning(ex, "Unauthorized request for {Path}", context.Request.Path);
            await WriteResponseAsync(context, StatusCodes.Status401Unauthorized, ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            logger.LogWarning(ex, "Resource was not found for {Path}", context.Request.Path);
            await WriteResponseAsync(context, StatusCodes.Status404NotFound, ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning(ex, "Invalid operation for {Path}", context.Request.Path);
            await WriteResponseAsync(context, StatusCodes.Status400BadRequest, ex.Message);
        }
        catch (ValidationException ex)
        {
            logger.LogWarning(ex, "Validation failure for {Path}", context.Request.Path);
            var errors = ex.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.ErrorMessage).Distinct().ToArray());

            await WriteResponseAsync(context, StatusCodes.Status400BadRequest, "Validation failed.", errors);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception for {Path}", context.Request.Path);
            var responseMessage = environment.IsDevelopment()
                ? ex.Message
                : "Server terefde gozlenilmez xeta bas verdi. Bir az sonra yeniden cehd edin.";

            await WriteResponseAsync(context, StatusCodes.Status500InternalServerError, responseMessage);
        }
    }

    private static async Task WriteResponseAsync(
        HttpContext context,
        int statusCode,
        string message,
        IDictionary<string, string[]>? errors = null)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var response = ApiResponse<string>.Fail(message, errors);

        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
