using HelpDesk.Application.Abstractions;
using HelpDesk.Application.Tickets;
using HelpDesk.Domain.Entities;

namespace HelpDesk.Tests.Unit;

internal class FakeTickets : ITicketRepository
{
    public Dictionary<int, Ticket> Stored { get; } = [];
    public List<Ticket> Added { get; } = [];
    public TicketSearchCriteria? LastCriteria { get; private set; }

    public Task<Ticket?> GetByIdAsync(int id, CancellationToken ct) => Task.FromResult(Stored.GetValueOrDefault(id));
    public Task<bool> ExistsAsync(int id, CancellationToken ct) => Task.FromResult(Stored.ContainsKey(id));
    public void Add(Ticket ticket) => Added.Add(ticket);

    public Task<(IReadOnlyList<Ticket> Items, int Total)> SearchAsync(
        TicketSearchCriteria criteria, CancellationToken ct)
    {
        LastCriteria = criteria;
        return Task.FromResult<(IReadOnlyList<Ticket>, int)>((Stored.Values.ToList(), 41));
    }
}

internal class FakeComments : ICommentRepository
{
    public List<Comment> Added { get; } = [];

    public void Add(Comment comment) => Added.Add(comment);

    public Task<IReadOnlyList<Comment>> GetByTicketAsync(int ticketId, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<Comment>>(Added.Where(c => c.TicketId == ticketId).ToList());
}

internal class FakeUsers(params User[] users) : IUserRepository
{
    public Task<User?> GetByEmailAsync(string email, CancellationToken ct) =>
        Task.FromResult(users.FirstOrDefault(u => u.Email == email));
}

internal class FakeUnitOfWork : IUnitOfWork
{
    public int Saves { get; private set; }

    public Task SaveChangesAsync(CancellationToken ct)
    {
        Saves++;
        return Task.CompletedTask;
    }
}

internal class FakeCurrentUser : ICurrentUser
{
    public string? Email { get; set; }
}

internal class FixedClock(DateTime utcNow) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => new(utcNow);
}
