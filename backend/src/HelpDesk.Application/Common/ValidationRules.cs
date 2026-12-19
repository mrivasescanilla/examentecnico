using System.Globalization;
using System.Text;
using FluentValidation;
using HelpDesk.Domain.Rules;

namespace HelpDesk.Application.Common;

internal static class ValidationRules
{
    public static IRuleBuilderOptions<T, string?> TicketTitle<T>(this IRuleBuilderInitial<T, string?> rule) =>
        rule.RequiredText(FieldLimits.TitleMin, FieldLimits.TitleMax)
            .Must(text => !HasLineBreaks(text!))
            .WithMessage("Debe estar en una sola línea.");

    public static IRuleBuilderOptions<T, string?> TicketDescription<T>(this IRuleBuilderInitial<T, string?> rule) =>
        rule.RequiredText(FieldLimits.DescriptionMin, FieldLimits.DescriptionMax);

    /// <summary>Texto requerido, con algo visible, largo acotado y sin caracteres de control.</summary>
    public static IRuleBuilderOptions<T, string?> RequiredText<T>(
        this IRuleBuilderInitial<T, string?> rule, int min, int max) =>
        rule.Cascade(CascadeMode.Stop)
            .Must(HasVisibleText).WithMessage("Es obligatorio.")
            .Must(text => HasValidLength(text!, min, max))
            .WithMessage($"Debe tener entre {min} y {max} caracteres.")
            .NoControlCharacters();

    public static IRuleBuilderOptions<T, string?> NoControlCharacters<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(text => text is null || !HasControlCharacters(text))
            .WithMessage("Contiene caracteres no permitidos.");

    public static IRuleBuilderOptions<T, string?> EnumName<T, TEnum>(this IRuleBuilder<T, string?> rule)
        where TEnum : struct, Enum =>
        rule.Must(value => value is null || EnumNames.IsValid<TEnum>(value))
            .WithMessage($"Valor inválido. Valores permitidos: {EnumNames.List<TEnum>()}.");

    // Se cuentan caracteres Unicode completos, igual que length() en SQLite. string.Length
    // cuenta un emoji como dos y dejaría pasar textos que la base rechaza.
    private static bool HasValidLength(string text, int min, int max)
    {
        var length = text.EnumerateRunes().Count();
        return length >= min && length <= max;
    }

    // Un texto solo con caracteres de formato, como el espacio de ancho cero (U+200B), se vería vacío.
    private static bool HasVisibleText(string? text) =>
        text is not null && text.EnumerateRunes().Any(rune =>
            !Rune.IsWhiteSpace(rune) && !Rune.IsControl(rune) && Rune.GetUnicodeCategory(rune) != UnicodeCategory.Format);

    private static bool HasLineBreaks(string text) =>
        text.Any(c => c is '\r' or '\n' or '\u2028' or '\u2029');

    private static bool HasControlCharacters(string text) =>
        text.Any(c => char.IsControl(c) && c is not ('\r' or '\n' or '\t'));
}
