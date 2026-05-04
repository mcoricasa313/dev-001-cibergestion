using System.Linq;
using System.Net;
using System.Text.Json;
using FluentValidation;

namespace NPS.Api.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
            var detail = string.Join("; ", ex.Errors.Select(e => e.ErrorMessage));
            await WriteProblemAsync(context, HttpStatusCode.BadRequest, "Validación", detail);
        }
        catch (UnauthorizedAccessException ex)
        {
            await WriteProblemAsync(context, HttpStatusCode.Unauthorized, "No autorizado", ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            var status = ex.Message.Contains("bloqueada", StringComparison.OrdinalIgnoreCase)
                ? HttpStatusCode.Forbidden
                : HttpStatusCode.BadRequest;

            await WriteProblemAsync(context, status, status == HttpStatusCode.Forbidden ? "Prohibido" : "Solicitud inválida", ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado");
            await WriteProblemAsync(context, HttpStatusCode.InternalServerError, "Error interno", "Ocurrió un error inesperado.");
        }
    }

    private static async Task WriteProblemAsync(HttpContext context, HttpStatusCode status, string title, string detail)
    {
        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)status;

        var payload = new
        {
            title,
            detail,
            status = (int)status
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
}
