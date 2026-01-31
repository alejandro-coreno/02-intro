using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using _02_intro.Models;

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
        var proyectos = obtenerProyectos().Take(3).ToList();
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


    // Metodo privado para obtener una lista de proyectos
    // Retorna una lista de objetos Proyecto con datos predefinidos
    // Estos datos pueden ser utilizados para mostrar en la vista principal
    private List<Proyecto> obtenerProyectos()
    {
        return new List<Proyecto>()
        {
            new Proyecto()
            {
                Titulo = "Proyecto 1",
                Descripcion= "E-Comerce para tienda de ropa",
                ImageUrl = "/img/proyecto1.webp",
                Link = "www.google.com"
            },
            new Proyecto()
            {
                Titulo = "Proyecto 2",
                Descripcion = "Aplicacion de tareas",
                ImageUrl = "/img/proyecto1.webp",
                Link = "www.google.com"
            },
            new Proyecto()
            {
                Titulo = "Proyecto 3",
                Descripcion = "Descripcion del proyecto 3",
                ImageUrl = "/img/proyecto1.webp",
                Link = "www.google.com"
            },new Proyecto()
            {
                Titulo = "Proyecto 4",
                Descripcion = "Descripcion del proyecto 4",
                ImageUrl = "/img/proyecto2.webp",
                Link = "www.google.com"
            },
        };
    }

}
