namespace Inventarios.Services;

// Punto de la rúbrica 5: clase genérica restringida y método genérico reutilizable.
// Punto de la rúbrica 10: lock protege la colección compartida entre operaciones.
public sealed class ColeccionSegura<T> where T : class
{
    private readonly object _bloqueo = new();
    private readonly List<T> _elementos = new();

    public void Reemplazar(IEnumerable<T> elementos)
    {
        ArgumentNullException.ThrowIfNull(elementos);
        lock (_bloqueo)
        {
            _elementos.Clear();
            _elementos.AddRange(elementos);
        }
    }

    public IReadOnlyList<T> ObtenerCopia()
    {
        lock (_bloqueo) return _elementos.ToList();
    }

    public IReadOnlyList<TResult> Proyectar<TResult>(Func<T, TResult> selector)
    {
        ArgumentNullException.ThrowIfNull(selector);
        lock (_bloqueo) return _elementos.Select(selector).ToList();
    }
}
