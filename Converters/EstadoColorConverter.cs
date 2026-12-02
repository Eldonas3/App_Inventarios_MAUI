using System.Globalization;

namespace Inventarios.Converters;

public sealed class EstadoColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => value?.ToString() switch
    {
        "Disponible" or "Autorizada" or "Entrada" => Color.FromArgb("#D1FAE5"),
        "Asignado" or "Pendiente" or "Asignacion" => Color.FromArgb("#FEF3C7"),
        "Baja" or "Rechazada" => Color.FromArgb("#FEE2E2"),
        "Retirado" => Color.FromArgb("#E2E8F0"),
        _ => Color.FromArgb("#E2E8F0")
    };

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
