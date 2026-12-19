using FluentValidation;
using HelpDesk.Application.Common;
using HelpDesk.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Api.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // El cliente cortó la conexión: no hay a quién responder.
        }
        catch (Exception exception) when (!context.Response.HasStarted)
        {
            var problem = ToProblem(context, exception);
            context.Response.Clear();
            await Problems.WriteAsync(context, problem);
        }
    }

    private ProblemDetails ToProblem(HttpContext context, Exception exception)
    {
        switch (exception)
        {
            case ValidationException ex:
                return Problems.Validation(context, ex.Errors.Select(e => (e.PropertyName, e.ErrorMessage)));

            case UnauthenticatedException ex:
                return Problems.Create(context, StatusCodes.Status401Unauthorized, "No autenticado.", ex.Message);

            case NotFoundException ex:
                return Problems.Create(context, StatusCodes.Status404NotFound, "Recurso no encontrado.", ex.Message);

            case ConflictException ex:
                logger.LogWarning("Conflicto en {Method} {Path}: {Reason}",
                    context.Request.Method, context.Request.Path, ex.Message);
                return Problems.Create(context, StatusCodes.Status409Conflict,
                    "La operación entra en conflicto con el estado actual.", ex.Message);

            case BadHttpRequestException ex:
                return Problems.Create(context, ex.StatusCode, "La petición no es válida.");

            default:
                logger.LogError(exception, "Error no controlado en {Method} {Path}",
                    context.Request.Method, context.Request.Path);
                return Problems.Create(context, StatusCodes.Status500InternalServerError,
                    "Ocurrió un error inesperado.", "Usa el traceId para reportar el problema.");
        }
    }
}
