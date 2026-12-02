using System.Globalization;
using Inventarios.Models;

namespace Inventarios.Converters;

public sealed class ActivoTarjetaConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not Activo activo) return string.Empty;
        return parameter?.ToString() switch
        {
            "Marca" => (activo as Electronico)?.Marca ?? "Mobiliario de oficina",
            "Serie" => (activo as Electronico)?.NoSerie ?? "Sin número de serie",
            "Tipo" => activo switch { EquipoRed => "RED", Electronico => "ELEC", _ => "OFI" },
            _ => string.Empty
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
