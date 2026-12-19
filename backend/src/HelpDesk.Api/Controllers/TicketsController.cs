using HelpDesk.Application.Common;
using HelpDesk.Application.Tickets;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Api.Controllers;

[ApiController]
[Route("api/tickets")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError, "application/problem+json")]
public class TicketsController(ITicketService tickets) : ControllerBase
{
    /// <summary>Lista tickets con filtros, búsqueda, orden y paginación.</summary>
    /// <response code="200">Página de tickets. Vacía si no hay coincidencias.</response>
    /// <response code="400">Algún filtro o parámetro de paginación es inválido.</response>
    [HttpGet]
    [ProducesResponseType<PagedResponse<TicketResponse>>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<PagedResponse<TicketResponse>>> Search(
        [FromQuery] TicketListRequest query, CancellationToken ct) =>
        Ok(await tickets.SearchAsync(query, ct));

    /// <summary>Obtiene un ticket por su Id.</summary>
    /// <response code="200">El ticket.</response>
    /// <response code="404">El ticket no existe.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType<TicketResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<TicketResponse>> GetById(int id, CancellationToken ct) =>
        Ok(await tickets.GetByIdAsync(id, ct));

    /// <summary>Crea un ticket en estado Open.</summary>
    /// <response code="201">Ticket creado. El header Location apunta a él.</response>
    /// <response code="400">Los datos son inválidos.</response>
    /// <response code="401">Falta X-User o no corresponde a un usuario.</response>
    [HttpPost]
    [ProducesResponseType<TicketResponse>(StatusCodes.Status201Created, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
    public async Task<ActionResult<TicketResponse>> Create(CreateTicketRequest request, CancellationToken ct)
    {
        var ticket = await tickets.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticket);
    }

    /// <summary>Actualiza título, descripción y prioridad.</summary>
    /// <response code="200">Ticket actualizado.</response>
    /// <response code="400">Los datos son inválidos.</response>
    /// <response code="401">Falta X-User o no corresponde a un usuario.</response>
    /// <response code="404">El ticket no existe.</response>
    /// <response code="409">El ticket está cerrado o cambió desde que se leyó.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType<TicketResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<TicketResponse>> Update(
        int id, UpdateTicketRequest request, CancellationToken ct) =>
        Ok(await tickets.UpdateAsync(id, request, ct));

    /// <summary>Cambia el estado del ticket.</summary>
    /// <remarks>
    /// Transiciones válidas: Open → InProgress o Closed; InProgress → Open o Resolved;
    /// Resolved → InProgress o Closed. Closed es un estado final.
    /// </remarks>
    /// <response code="200">Estado actualizado.</response>
    /// <response code="400">El estado enviado no existe.</response>
    /// <response code="401">Falta X-User o no corresponde a un usuario.</response>
    /// <response code="404">El ticket no existe.</response>
    /// <response code="409">La transición no está permitida u otro usuario lo modificó a la vez.</response>
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType<TicketResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<TicketResponse>> ChangeStatus(
        int id, ChangeTicketStatusRequest request, CancellationToken ct) =>
        Ok(await tickets.ChangeStatusAsync(id, request, ct));
}
