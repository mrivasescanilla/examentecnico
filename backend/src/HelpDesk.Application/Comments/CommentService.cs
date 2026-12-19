using FluentValidation;
using HelpDesk.Application.Abstractions;
using HelpDesk.Application.Common;
using HelpDesk.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace HelpDesk.Application.Comments;

public interface ICommentService
{
    Task<IReadOnlyList<CommentResponse>> GetByTicketAsync(int ticketId, CancellationToken ct);
    Task<CommentResponse> CreateAsync(int ticketId, CreateCommentRequest request, CancellationToken ct);
}

public class CommentService(
    ITicketRepository tickets,
    ICommentRepository comments,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    IValidator<CreateCommentRequest> validator,
    TimeProvider clock,
    ILogger<CommentService> logger) : ICommentService
{
    public async Task<IReadOnlyList<CommentResponse>> GetByTicketAsync(int ticketId, CancellationToken ct)
    {
        await EnsureTicketExistsAsync(ticketId, ct);
        var items = await comments.GetByTicketAsync(ticketId, ct);
        return items.Select(CommentResponse.From).ToList();
    }

    public async Task<CommentResponse> CreateAsync(
        int ticketId, CreateCommentRequest request, CancellationToken ct)
    {
        var user = await currentUser.GetRequiredAsync(ct);

        request = request with { Text = request.Text?.Trim() };
        await validator.ValidateAndThrowAsync(request, ct);
        await EnsureTicketExistsAsync(ticketId, ct);

        var comment = new Comment(ticketId, request.Text!, user, clock.GetUtcNow().UtcDateTime);
        comments.Add(comment);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("Comentario {CommentId} agregado al ticket {TicketId} por el usuario {UserId}",
            comment.Id, ticketId, user.Id);
        return CommentResponse.From(comment);
    }

    private async Task EnsureTicketExistsAsync(int ticketId, CancellationToken ct)
    {
        if (!await tickets.ExistsAsync(ticketId, ct))
            throw new NotFoundException($"No existe el ticket {ticketId}.");
    }
}
