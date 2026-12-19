using HelpDesk.Application.Abstractions;
using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Common;

public interface ICurrentUserService
{
    /// <exception cref="UnauthenticatedException">Falta la identidad o no corresponde a un usuario.</exception>
    Task<User> GetRequiredAsync(CancellationToken ct);
}

public class CurrentUserService(ICurrentUser currentUser, IUserRepository users) : ICurrentUserService
{
    public async Task<User> GetRequiredAsync(CancellationToken ct)
    {
        var email = currentUser.Email?.Trim();
        var user = string.IsNullOrEmpty(email) ? null : await users.GetByEmailAsync(email, ct);

        return user ?? throw new UnauthenticatedException(
            "Se requiere el header X-User con el email de un usuario registrado.");
    }
}
