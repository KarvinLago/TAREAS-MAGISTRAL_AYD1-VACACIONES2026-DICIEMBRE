namespace MenuHU04.Models;

/// <summary>
/// Representa un producto del menú y encapsula las reglas de su disponibilidad.
/// </summary>
public class Producto
{
    public int Id { get; init; }
    public string Nombre { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public bool Activo { get; private set; }

    public Producto(int id, string nombre, string categoria, decimal precio, bool activo = true)
    {
        Id = id;
        Nombre = nombre;
        Categoria = categoria;
        Precio = precio;
        Activo = activo;
    }

    public void Activar()
    {
        Activo = true;
    }

    public void Desactivar()
    {
        Activo = false;
    }

    public void CambiarEstado()
    {
        if (Activo)
        {
            Desactivar();
        }
        else
        {
            Activar();
        }
    }
}
