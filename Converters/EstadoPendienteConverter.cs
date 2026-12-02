using System.Globalization;
using Inventarios.Models.Enums;

namespace Inventarios.Converters;

public sealed class EstadoPendienteConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is EstadoSolicitud estado && estado == EstadoSolicitud.Pendiente;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
