using Inventarios.Models;

namespace Inventarios.Services.Interfaces;

public interface IMovimientoService
{
    Task<IReadOnlyList<Movimiento>> ObtenerTodosAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Empleado>> ObtenerEmpleadosAsync(CancellationToken cancellationToken = default);
    Task<int> RegistrarAsync(Movimiento movimiento, CancellationToken cancellationToken = default);
    Task AsignarAsync(int idActivo, int idEmpleado, Usuario registradoPor, CancellationToken cancellationToken = default);
    Task RetirarAsync(int idActivo, Usuario registradoPor, CancellationToken cancellationToken = default);
    Task DarBajaAsync(int idActivo, Usuario registradoPor, CancellationToken cancellationToken = default);
}
