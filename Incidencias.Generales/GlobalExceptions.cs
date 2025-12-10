using Incidencias.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Security.Claims;

namespace ClasesGenerales
{
    public class GlobalExceptions
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptions> _logger;
        private readonly IHostEnvironment _env;

        public GlobalExceptions(RequestDelegate next, ILogger<GlobalExceptions> logger, IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                // LOGGING TÉCNICO CON CONTEXTO DE SEGURIDAD
                var userName = context.User.Identity?.IsAuthenticated == true
                    ? context.User.Identity.Name
                    : "Anonymous";

                var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "N/A";

                _logger.LogError(ex,
                    "ERROR Fatal | User: {User} (ID: {UserId}) | Path: {Path} | Method: {Method} | Error: {Message}",
                    userName, userId, context.Request.Path, context.Request.Method, ex.Message);

                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";

            // Mapeo de errores a códigos HTTP
            context.Response.StatusCode = ex switch
            {
                KeyNotFoundException => (int)HttpStatusCode.NotFound,       // 404
                ArgumentException => (int)HttpStatusCode.BadRequest,        // 400
                InvalidOperationException => (int)HttpStatusCode.Conflict,  // 409 (Reglas de negocio)
                UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized, // 401
                _ => (int)HttpStatusCode.InternalServerError                // 500
            };

            var response = new ErrorResponse
            {
                StatusCode = context.Response.StatusCode,
                Message = ex.Message, // Mensaje seguro para el cliente
                Details = _env.IsDevelopment() ? ex.StackTrace : null // StackTrace solo en Dev
            };

            await context.Response.WriteAsJsonAsync(response);
        }
    }
}
