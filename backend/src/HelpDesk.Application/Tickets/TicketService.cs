using FluentValidation;
using HelpDesk.Application.Abstractions;
using HelpDesk.Application.Common;
using HelpDesk.Domain.Entities;
using HelpDesk.Domain.Enums;
using HelpDesk.Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace HelpDesk.Application.Tickets;

public interface ITicketService
{
    Task<PagedResponse<TicketResponse>> SearchAsync(TicketListRequest request, CancellationToken ct);
    Task<TicketResponse> GetByIdAsync(int id, CancellationToken ct);
    Task<TicketResponse> CreateAsync(CreateTicketRequest request, CancellationToken ct);
    Task<TicketResponse> UpdateAsync(int id, UpdateTicketRequest request, CancellationToken ct);
    Task<TicketResponse> ChangeStatusAsync(int id, ChangeTicketStatusRequest request, CancellationToken ct);
}

public class TicketService(
    ITicketRepository tickets,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    IValidator<TicketListRequest> listValidator,
    IValidator<CreateTicketRequest> createValidator,
    IValidator<UpdateTicketRequest> updateValidator,
    IValidator<ChangeTicketStatusRequest> statusValidator,
    TimeProvider clock,
    ILogger<TicketService> logger) : ITicketService
{
    private DateTime UtcNow => clock.GetUtcNow().UtcDateTime;

    public async Task<PagedResponse<TicketResponse>> SearchAsync(TicketListRequest request, CancellationToken ct)
    {
        await listValidator.ValidateAndThrowAsync(request, ct);

        var criteria = new TicketSearchCriteria(
            ParseOrNull<TicketStatus>(request.Status),
            ParseOrNull<TicketPriority>(request.Priority),
            string.IsNullOrWhiteSpace(request.Q) ? null : request.Q.Trim(),
            request.Page,
            request.PageSize,
            ParseOrNull<TicketSortField>(request.SortBy) ?? TicketSortField.CreatedAt,
            ParseOrNull<SortDirection>(request.SortDir) ?? SortDirection.Desc);

        var (items, total) = await tickets.SearchAsync(criteria, ct);

        return new PagedResponse<TicketResponse>(
            items.Select(TicketResponse.From).ToList(), request.Page, request.PageSize, total);
    }

    public async Task<TicketResponse> GetByIdAsync(int id, CancellationToken ct) =>
        TicketResponse.From(await GetRequiredAsync(id, ct));

    public async Task<TicketResponse> CreateAsync(CreateTicketRequest request, CancellationToken ct)
    {
        var user = await currentUser.GetRequiredAsync(ct);

        request = request with { Title = request.Title?.Trim(), Description = request.Description?.Trim() };
        await createValidator.ValidateAndThrowAsync(request, ct);

        var priority = ParseOrNull<TicketPriority>(request.Priority) ?? TicketPriority.Medium;
        var ticket = new Ticket(request.Title!, request.Description!, priority, user, UtcNow);

        tickets.Add(ticket);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("Ticket {TicketId} creado por el usuario {UserId} con prioridad {Priority}",
            ticket.Id, user.Id, ticket.Priority);
        return TicketResponse.From(ticket);
    }

    public async Task<TicketResponse> UpdateAsync(int id, UpdateTicketRequest request, CancellationToken ct)
    {
        var user = await currentUser.GetRequiredAsync(ct);

        request = request with { Title = request.Title?.Trim(), Description = request.Description?.Trim() };
        await updateValidator.ValidateAndThrowAsync(request, ct);

        var ticket = await GetRequiredAsync(id, ct);
        if (ticket.UpdatedAt != request.UpdatedAt!.Value.UtcDateTime)
            throw new ConflictException("El ticket cambió después de que lo leíste. Vuelve a cargarlo e intenta de nuevo.");

        ticket.Update(request.Title!, request.Description!,
            EnumNames.Parse<TicketPriority>(request.Priority!), UtcNow);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("Ticket {TicketId} editado por el usuario {UserId}", ticket.Id, user.Id);
        return TicketResponse.From(ticket);
    }

    public async Task<TicketResponse> ChangeStatusAsync(
        int id, ChangeTicketStatusRequest request, CancellationToken ct)
    {
        var user = await currentUser.GetRequiredAsync(ct);
        await statusValidator.ValidateAndThrowAsync(request, ct);

        var ticket = await GetRequiredAsync(id, ct);
        var previous = ticket.Status;
        ticket.ChangeStatus(EnumNames.Parse<TicketStatus>(request.Status!), UtcNow);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("Ticket {TicketId} pasó de {PreviousStatus} a {NewStatus} por el usuario {UserId}",
            ticket.Id, previous, ticket.Status, user.Id);
        return TicketResponse.From(ticket);
    }

    private async Task<Ticket> GetRequiredAsync(int id, CancellationToken ct) =>
        await tickets.GetByIdAsync(id, ct) ?? throw new NotFoundException($"No existe el ticket {id}.");

    private static TEnum? ParseOrNull<TEnum>(string? value) where TEnum : struct, Enum =>
        value is null ? null : EnumNames.Parse<TEnum>(value);
}
