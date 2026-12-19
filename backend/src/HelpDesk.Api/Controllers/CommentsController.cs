using HelpDesk.Application.Comments;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Api.Controllers;

[ApiController]
[Route("api/tickets/{ticketId:int}/comments")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError, "application/problem+json")]
public class CommentsController(ICommentService comments) : ControllerBase
{
    /// <summary>Lista los comentarios de un ticket, del más antiguo al más nuevo.</summary>
    /// <response code="200">Comentarios del ticket.</response>
    /// <response code="404">El ticket no existe.</response>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CommentResponse>>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<IReadOnlyList<CommentResponse>>> GetAll(int ticketId, CancellationToken ct) =>
        Ok(await comments.GetByTicketAsync(ticketId, ct));

    /// <summary>Agrega un comentario a un ticket.</summary>
    /// <response code="201">Comentario creado.</response>
    /// <response code="400">El texto es inválido.</response>
    /// <response code="401">Falta X-User o no corresponde a un usuario.</response>
    /// <response code="404">El ticket no existe.</response>
    [HttpPost]
    [ProducesResponseType<CommentResponse>(StatusCodes.Status201Created, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<CommentResponse>> Create(
        int ticketId, CreateCommentRequest request, CancellationToken ct)
    {
        var comment = await comments.CreateAsync(ticketId, request, ct);
        return CreatedAtAction(nameof(GetAll), new { ticketId }, comment);
    }
}
