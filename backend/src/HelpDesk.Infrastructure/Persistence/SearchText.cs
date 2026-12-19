using System.Globalization;
using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Infrastructure.Persistence;

/// <summary>Permite buscar sin distinguir mayúsculas ni acentos, algo que SQLite no hace por sí mismo.</summary>
public static class SearchText
{
    public const string FunctionName = "search_text";

    /// <summary>Pasa a minúsculas y quita los acentos: "SESIÓN" queda como "sesion".</summary>
    public static string Normalize(string text)
    {
        // FormD separa cada letra de su acento, para poder descartarlo.
        var letters = text.Normalize(NormalizationForm.FormD)
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark);
        return string.Concat(letters).ToLowerInvariant();
    }

    /// <summary>Registra <see cref="Normalize"/> en la conexión, para usarla dentro de las consultas.</summary>
    public static void Register(DbContext db) =>
        ((SqliteConnection)db.Database.GetDbConnection())
            .CreateFunction<string, string>(FunctionName, Normalize, isDeterministic: true);
}
