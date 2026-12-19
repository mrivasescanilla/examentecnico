using HelpDesk.Application.Abstractions;

namespace HelpDesk.Api.Security;

/// <summary>
/// Stub de autenticación: confía en el header X-User. No es seguro para producción, porque
/// cualquiera puede enviar el email de otro. Para usar JWT basta reemplazar esta clase.
/// </summary>
public class HeaderCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public const string HeaderName = "X-User";

    public string? Email => accessor.HttpContext?.Request.Headers[HeaderName].ToString();
}
