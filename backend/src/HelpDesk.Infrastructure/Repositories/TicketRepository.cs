using System.Linq.Expressions;
using HelpDesk.Application.Abstractions;
using HelpDesk.Application.Tickets;
using HelpDesk.Domain.Entities;
using HelpDesk.Domain.Enums;
using HelpDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Infrastructure.Repositories;

public class TicketRepository(HelpDeskDbContext db) : ITicketRepository
{
    public Task<Ticket?> GetByIdAsync(int id, CancellationToken ct) =>
        db.Tickets.Include(t => t.CreatedBy).FirstOrDefaultAsync(t => t.Id == id, ct);

    public Task<bool> ExistsAsync(int id, CancellationToken ct) =>
        db.Tickets.AnyAsync(t => t.Id == id, ct);

    public async Task<(IReadOnlyList<Ticket> Items, int Total)> SearchAsync(
        TicketSearchCriteria criteria, CancellationToken ct)
    {
        var query = db.Tickets.AsNoTracking();

        if (criteria.Status is { } status)
            query = query.Where(t => t.Status == status);

        if (criteria.Priority is { } priority)
            query = query.Where(t => t.Priority == priority);

        if (criteria.Text is { } text)
        {
            SearchText.Register(db);
            var normalized = SearchText.Normalize(text);
            query = query.Where(t => SearchText.Normalize(t.Title).Contains(normalized)
                                  || SearchText.Normalize(t.Description).Contains(normalized));
        }

        var total = await query.CountAsync(ct);
        var items = await Sort(query, criteria.SortBy, criteria.SortDir)
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Take(criteria.PageSize)
            .Include(t => t.CreatedBy)
            .ToListAsync(ct);

        return (items, total);
    }

    public void Add(Ticket ticket) => db.Tickets.Add(ticket);

    private static IQueryable<Ticket> Sort(IQueryable<Ticket> query, TicketSortField field, SortDirection direction) =>
        field switch
        {
            TicketSortField.UpdatedAt => OrderBy(query, t => t.UpdatedAt, direction),
            TicketSortField.Title => OrderBy(query, t => t.Title, direction),
            // Se guardan como texto: sin este CASE el orden sería alfabético.
            TicketSortField.Priority => OrderBy(query, t =>
                t.Priority == TicketPriority.Low ? 0 :
                t.Priority == TicketPriority.Medium ? 1 :
                t.Priority == TicketPriority.High ? 2 : 3, direction),
            TicketSortField.Status => OrderBy(query, t =>
                t.Status == TicketStatus.Open ? 0 :
                t.Status == TicketStatus.InProgress ? 1 :
                t.Status == TicketStatus.Resolved ? 2 : 3, direction),
            _ => OrderBy(query, t => t.CreatedAt, direction)
        };

    // El Id desempata para que la paginación sea estable.
    private static IQueryable<Ticket> OrderBy<TKey>(
        IQueryable<Ticket> query, Expression<Func<Ticket, TKey>> key, SortDirection direction) =>
        direction == SortDirection.Asc
            ? query.OrderBy(key).ThenBy(t => t.Id)
            : query.OrderByDescending(key).ThenByDescending(t => t.Id);
}
