namespace HelpDesk.Application.Abstractions;

/// <summary>Identidad declarada en la petición. Hoy viene de un header; puede reemplazarse por JWT.</summary>
public interface ICurrentUser
{
    string? Email { get; }
}
