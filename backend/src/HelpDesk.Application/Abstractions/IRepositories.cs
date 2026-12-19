using HelpDesk.Application.Tickets;
using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Abstractions;

public interface ITicketRepository
{
    Task<Ticket?> GetByIdAsync(int id, CancellationToken ct);
    Task<bool> ExistsAsync(int id, CancellationToken ct);
    Task<(IReadOnlyList<Ticket> Items, int Total)> SearchAsync(TicketSearchCriteria criteria, CancellationToken ct);
    void Add(Ticket ticket);
}

public interface ICommentRepository
{
    Task<IReadOnlyList<Comment>> GetByTicketAsync(int ticketId, CancellationToken ct);
    void Add(Comment comment);
}

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct);
}

public interface IUnitOfWork
{
    /// <exception cref="Domain.Exceptions.ConflictException">Otro proceso modificó el mismo registro.</exception>
    Task SaveChangesAsync(CancellationToken ct);
}
