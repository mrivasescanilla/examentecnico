using HelpDesk.Application.Abstractions;
using HelpDesk.Domain.Entities;
using HelpDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Infrastructure.Repositories;

public class CommentRepository(HelpDeskDbContext db) : ICommentRepository
{
    public async Task<IReadOnlyList<Comment>> GetByTicketAsync(int ticketId, CancellationToken ct) =>
        await db.Comments.AsNoTracking()
            .Include(c => c.CreatedBy)
            .Where(c => c.TicketId == ticketId)
            .OrderBy(c => c.CreatedAt).ThenBy(c => c.Id)
            .ToListAsync(ct);

    public void Add(Comment comment) => db.Comments.Add(comment);
}
