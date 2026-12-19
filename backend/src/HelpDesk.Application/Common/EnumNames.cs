namespace HelpDesk.Application.Common;

/// <summary>Convierte nombres a enums sin aceptar números ni combinaciones, que Enum.TryParse sí admite.</summary>
public static class EnumNames
{
    public static bool IsValid<TEnum>(string? value) where TEnum : struct, Enum =>
        Enum.GetNames<TEnum>().Contains(value, StringComparer.OrdinalIgnoreCase);

    public static TEnum Parse<TEnum>(string value) where TEnum : struct, Enum =>
        IsValid<TEnum>(value)
            ? Enum.Parse<TEnum>(value, ignoreCase: true)
            : throw new ArgumentException($"Valor inválido para {typeof(TEnum).Name}.", nameof(value));

    public static string List<TEnum>() where TEnum : struct, Enum =>
        string.Join(", ", Enum.GetNames<TEnum>());
}
