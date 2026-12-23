using MenuHU04.Models;
using Microsoft.AspNetCore.Mvc;

namespace MenuHU04.Controllers;

public class MenuAdminController : Controller
{
    private readonly IProductoRepositorio _repositorio;

    public MenuAdminController(IProductoRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var productos = _repositorio.ObtenerTodos();
        return View(productos);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CambiarEstado(int id)
    {
        var producto = _repositorio.CambiarEstado(id);
        if (producto is null)
        {
            return NotFound();
        }

        var estadoTexto = producto.Activo ? "Activo" : "Inactivo";
        TempData["Mensaje"] = $"El producto \"{producto.Nombre}\" cambió a estado {estadoTexto}.";

        return RedirectToAction(nameof(Index));
    }
}
