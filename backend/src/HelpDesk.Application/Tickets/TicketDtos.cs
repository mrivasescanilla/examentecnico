using HelpDesk.Domain.Entities;
using HelpDesk.Domain.Enums;

namespace HelpDesk.Application.Tickets;

/// <summary>Datos para crear un ticket. El estado inicial siempre es Open.</summary>
public record CreateTicketRequest
{
    /// <summary>Título, entre 5 y 120 caracteres.</summary>
    /// <example>No puedo acceder a la VPN</example>
    public string? Title { get; init; }

    /// <summary>Descripción, entre 10 y 2000 caracteres.</summary>
    /// <example>La conexión se corta a los pocos segundos de iniciar.</example>
    public string? Description { get; init; }

    /// <summary>Low, Medium, High o Critical. Si se omite, Medium.</summary>
    /// <example>High</example>
    public string? Priority { get; init; }
}

/// <summary>Campos editables de un ticket. El estado se cambia con PATCH.</summary>
public record UpdateTicketRequest
{
    /// <summary>Título, entre 5 y 120 caracteres.</summary>
    /// <example>No puedo acceder a la VPN</example>
    public string? Title { get; init; }

    /// <summary>Descripción, entre 10 y 2000 caracteres.</summary>
    /// <example>La conexión se corta a los pocos segundos de iniciar.</example>
    public string? Description { get; init; }

    /// <summary>Low, Medium, High o Critical. Obligatorio.</summary>
    /// <example>Critical</example>
    public string? Priority { get; init; }

    /// <summary>
    /// El updatedAt recibido al leer el ticket, sin modificar. Si el ticket cambió desde entonces, devuelve 409.
    /// </summary>
    /// <example>2026-12-03T15:00:00Z</example>
    public DateTimeOffset? UpdatedAt { get; init; }
}

public record ChangeTicketStatusRequest
{
    /// <summary>Open, InProgress, Resolved o Closed.</summary>
    /// <example>InProgress</example>
    public string? Status { get; init; }
}

/// <summary>Filtros, orden y paginación del listado.</summary>
public record TicketListRequest
{
    public const int DefaultPageSize = 20;

    /// <summary>Open, InProgress, Resolved o Closed.</summary>
    public string? Status { get; init; }

    /// <summary>Low, Medium, High o Critical.</summary>
    public string? Priority { get; init; }

    /// <summary>Texto a buscar en título y descripción.</summary>
    public string? Q { get; init; }

    /// <summary>Número de página, desde 1.</summary>
    public int Page { get; init; } = 1;

    /// <summary>Tickets por página, entre 1 y 100.</summary>
    public int PageSize { get; init; } = DefaultPageSize;

    /// <summary>CreatedAt (por defecto), UpdatedAt, Priority, Status o Title.</summary>
    public string? SortBy { get; init; }

    /// <summary>Asc o Desc (por defecto).</summary>
    public string? SortDir { get; init; }
}

public record TicketResponse(
    int Id,
    string Title,
    string Description,
    TicketPriority Priority,
    TicketStatus Status,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    string CreatedBy)
{
    public static TicketResponse From(Ticket ticket) => new(
        ticket.Id, ticket.Title, ticket.Description, ticket.Priority, ticket.Status,
        ticket.CreatedAt, ticket.UpdatedAt, ticket.CreatedBy.Email);
}
