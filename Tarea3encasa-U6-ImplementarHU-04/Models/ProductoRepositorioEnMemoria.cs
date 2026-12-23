namespace MenuHU04.Models;

/// <summary>
/// Repositorio en memoria compartido durante la ejecución de la aplicación.
/// </summary>
public class ProductoRepositorioEnMemoria : IProductoRepositorio
{
    private readonly object _sync = new();
    private readonly List<Producto> _productos =
    [
        new Producto(1, "Café americano", "Bebidas", 12.00m, activo: true),
        new Producto(2, "Refacción de pollo", "Comida", 18.00m, activo: true),
        new Producto(3, "Jugo de naranja", "Bebidas", 10.00m, activo: false),
        new Producto(4, "Sándwich mixto", "Comida", 15.00m, activo: true),
        new Producto(5, "Pastel de chocolate", "Postres", 20.00m, activo: false),
        new Producto(6, "Agua pura", "Bebidas", 6.00m, activo: true)
    ];

    public IReadOnlyList<Producto> ObtenerTodos()
    {
        lock (_sync)
        {
            return _productos.ToList();
        }
    }

    public IReadOnlyList<Producto> ObtenerActivos()
    {
        lock (_sync)
        {
            return _productos.Where(p => p.Activo).ToList();
        }
    }

    public Producto? CambiarEstado(int id)
    {
        lock (_sync)
        {
            var producto = _productos.FirstOrDefault(p => p.Id == id);
            if (producto is null)
            {
                return null;
            }

            producto.CambiarEstado();
            return producto;
        }
    }
}
