using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using _02_intro.Models;
using _02_intro.Services.Repository;

namespace _02_intro.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    // Inyeccion de dependencias del repositorio de proyectos
    private readonly IProyectoRepo _proyectosRepo;

    // Constructor del controlador que recibe el logger y el repositorio de proyectos
    // Asignamos los parametros a las variables privadas
    public HomeController(ILogger<HomeController> logger, IProyectoRepo proyectosRepo)
    {
        _logger = logger;
        _proyectosRepo = proyectosRepo;
    }

    // Conjunto de acciones para manejar las vistas principales del sitio web
    // Se raliza una peticion GET para mostrar la vista
    // Indicamo que retornamos una vista con el nombre index_()
    // al tener otro nombre la vista debemos especificarlo en el return View("nombreVista")

    // Realizamos la creacion de un objeto Persona
    // Enviamos el objeto Persona a la vista para ser mostrado
    public IActionResult Index()
    {
        var proyectos = _proyectosRepo.ObtenerProyectos().Take(3).ToList();  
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
