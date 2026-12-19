namespace HelpDesk.Domain.Exceptions;

/// <summary>La operación es válida en forma, pero choca con el estado actual del recurso.</summary>
public class ConflictException(string message) : Exception(message);
