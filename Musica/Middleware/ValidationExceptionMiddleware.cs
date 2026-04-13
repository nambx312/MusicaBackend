using FluentValidation;
using Musica.Application.Common;
using System.Net;
using System.Text.Json;

namespace Musica.Middleware;

public class ValidationExceptionMiddleware
{
    private readonly ILogger<ValidationExceptionMiddleware> _logger;
    private readonly RequestDelegate _next;

    public ValidationExceptionMiddleware(RequestDelegate next, ILogger<ValidationExceptionMiddleware> logger)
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
        catch (ValidationException ex)
        {
            _logger.LogWarning("Validation failed: {Errors}", string.Join("; ", ex.Errors.Select(e => e.ErrorMessage)));

            var errors = ex.Errors
                .Select(e => new { e.PropertyName, e.ErrorMessage })
                .ToArray();

            var response = new ApiResponse<object>(
                false,
                "Validation failed",
                Errors: errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}").ToArray()
            );

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}

public static class ValidationExceptionMiddlewareExtensions
{
    public static IApplicationBuilder UseValidationExceptionHandler(this IApplicationBuilder app)
    {
        return app.UseMiddleware<ValidationExceptionMiddleware>();
    }
}

