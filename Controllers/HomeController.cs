using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using _02_intro.Models;
using _02_intro.Services;

namespace _02_intro.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    // Conjunto de acciones para manejar las vistas principales del sitio web
    // Se raliza una peticion GET para mostrar la vista
    // Indicamo que retornamos una vista con el nombre index_()
    // al tener otro nombre la vista debemos especificarlo en el return View("nombreVista")

    // Realizamos la creacion de un objeto Persona
    // Enviamos el objeto Persona a la vista para ser mostrado
    public IActionResult Index()
    {
        var repo = new ProyectosRepo();
        var proyectos = repo.ObtenerProyectos().Take(3).ToList();  
        var modelo = new HomeIndexViewModel(){Proyectos = proyectos};
        return View(modelo);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

}
