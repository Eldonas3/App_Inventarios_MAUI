using System.Globalization;

namespace Inventarios.Converters;

public sealed class EstadoTextoColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => value?.ToString() switch
    {
        "Disponible" or "Autorizada" or "Entrada" => Color.FromArgb("#065F46"),
        "Asignado" or "Pendiente" or "Asignacion" => Color.FromArgb("#92400E"),
        "Baja" or "Rechazada" => Color.FromArgb("#991B1B"),
        "Retirado" => Color.FromArgb("#334155"),
        _ => Color.FromArgb("#334155")
    };

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
