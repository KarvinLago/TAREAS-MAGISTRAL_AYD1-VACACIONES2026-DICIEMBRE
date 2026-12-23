namespace MenuHU04.Models;

/// <summary>
/// Contrato de acceso a los productos del menú.
/// </summary>
public interface IProductoRepositorio
{
    IReadOnlyList<Producto> ObtenerTodos();
    IReadOnlyList<Producto> ObtenerActivos();
    Producto? CambiarEstado(int id);
}
