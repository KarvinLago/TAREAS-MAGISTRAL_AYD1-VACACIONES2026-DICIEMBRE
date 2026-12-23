using MenuHU04.Models;
using Microsoft.AspNetCore.Mvc;

namespace MenuHU04.Controllers;

public class MenuController : Controller
{
    private readonly IProductoRepositorio _repositorio;

    public MenuController(IProductoRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var productosActivos = _repositorio.ObtenerActivos();
        return View(productosActivos);
    }
}
