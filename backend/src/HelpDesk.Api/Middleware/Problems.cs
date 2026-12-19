using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Api.Middleware;

/// <summary>Formato único de error (RFC 7807) para el middleware y el model binding.</summary>
public static class Problems
{
    public static ProblemDetails Create(HttpContext context, int status, string title, string? detail = null) =>
        Complete(context, new ProblemDetails { Status = status, Title = title, Detail = detail });

    public static ProblemDetails Validation(HttpContext context, IEnumerable<(string Field, string Message)> errors) =>
        Complete(context, new ValidationProblemDetails(errors
            .GroupBy(e => JsonNamingPolicy.CamelCase.ConvertName(e.Field), e => e.Message)
            .ToDictionary(g => g.Key, g => g.Distinct().ToArray()))
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Hay datos inválidos en la petición."
        });

    public static IActionResult FromModelState(ActionContext context)
    {
        // Los errores de JSON ("$...") incluyen nombres de tipos internos: se reemplazan por uno genérico.
        var errors = context.ModelState
            .Where(entry => entry.Value!.Errors.Count > 0)
            .Select(entry => entry.Key.Length == 0 || entry.Key == "request" || entry.Key.StartsWith('$')
                ? ("body", "El cuerpo debe ser un JSON válido con los tipos esperados.")
                : (entry.Key, "El valor no tiene el formato esperado."));

        return new BadRequestObjectResult(Validation(context.HttpContext, errors))
        {
            ContentTypes = { "application/problem+json" }
        };
    }

    /// <summary>Escribe el error como problem+json, sin importar el header Accept.</summary>
    public static Task WriteAsync(HttpContext context, ProblemDetails problem)
    {
        context.Response.StatusCode = problem.Status!.Value;
        return context.Response.WriteAsJsonAsync(
            problem, problem.GetType(), options: null, contentType: "application/problem+json");
    }

    public static ProblemDetails Complete(HttpContext context, ProblemDetails problem)
    {
        problem.Instance = context.Request.Path;
        problem.Extensions["traceId"] = Activity.Current?.Id ?? context.TraceIdentifier;
        return problem;
    }
}
