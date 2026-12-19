using HelpDesk.Application.Abstractions;
using HelpDesk.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Infrastructure.Persistence;

public class UnitOfWork(HelpDeskDbContext db) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException(
                "Otro usuario modificó el registro al mismo tiempo. Vuelve a cargarlo e intenta de nuevo.");
        }
    }
}
