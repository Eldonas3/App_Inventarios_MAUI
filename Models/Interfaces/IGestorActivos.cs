namespace Inventarios.Models.Interfaces;

// Punto de la rúbrica 3: contrato para las operaciones de inventario del técnico.
public interface IGestorActivos
{
    void RegistrarEntrada(Activo activo, Bodega bodega);
    void RegistrarRetiro(Activo activo);
    Solicitud SolicitarBaja(Activo activo, string motivo);
    void RegistrarTrasladoABodegaBajas(Activo activo, Bodega bodegaBajas);
}
