using System.Net;
using System.Text.Json;
using Exceptions;
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger)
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
        catch(Exception ex)
        {
            _logger.LogError(
                ex,
                ex.Message
            );

            await HandleExceptionAsync(
                context,
                ex
            );
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType =
            "application/json";

        object response = exception switch
        {
            NotFoundException ex =>
            new
            {
                status = false,
                message = ex.Message,
                errors = (object?)null
            },
        
            BadRequestException ex =>
            new
            {
                status = false,
                message = ex.Message,
                errors = (object?)null
            },
        
            ValidationException ex =>
            new
            {
                status = false,
                message = ex.Message,
                errors = ex.Errors
            },
        
            _ =>
            new
            {
                status = false,
                message = "Internal server error",
                errors = (object?)null
            }
        };

        context.Response.StatusCode =
            exception switch
            {
                NotFoundException =>
                    StatusCodes.Status404NotFound,

                BadRequestException =>
                    StatusCodes.Status400BadRequest,

                ValidationException =>
                    StatusCodes.Status400BadRequest,

                _ =>
                    StatusCodes.Status500InternalServerError
            };

        await context.Response.WriteAsJsonAsync(response);
    }
}