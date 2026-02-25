using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using _02_intro.Models;
using _02_intro.Services.Repository;
using _02_intro.Services;

namespace _02_intro.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    // Inyeccion de dependencias del repositorio de proyectos
    private readonly IProyectoRepo _proyectosRepo;

    // Inyeccion de dependencias de los servicios para demostrar los diferentes tipos de ciclo de vida de los servicios
    private readonly ServicioTransitorio1 _servicioTransitorio;
    private readonly ServicioDelimitado1 _servicioDelimitado;
    private readonly ServicioUnico1 _servicioUnico;


    // ejemplo de inyeccion de dependencias de un servicio transitorio, delimitado y unico en el controlador

    private readonly ServicioTransitorio1 _servicioTransitorio1;
    private readonly ServicioDelimitado1 _servicioDelimitado1;
    private readonly ServicioUnico1 _servicioUnico1;

    // Constructor del controlador que recibe el logger y el repositorio de proyectos
    // Asignamos los parametros a las variables privadas
    public HomeController(ILogger<HomeController> logger, IProyectoRepo proyectosRepo, ServicioTransitorio1 servicioTransitorio, ServicioDelimitado1 servicioDelimitado, ServicioUnico1 servicioUnico, ServicioTransitorio1 servicioTransitorio1, ServicioDelimitado1 servicioDelimitado1, ServicioUnico1 servicioUnico1)
    {
        _logger = logger;
        _proyectosRepo = proyectosRepo;
        _servicioTransitorio = servicioTransitorio;
        _servicioDelimitado = servicioDelimitado;
        _servicioUnico = servicioUnico;

        _servicioTransitorio1 = servicioTransitorio1;
        _servicioDelimitado1 = servicioDelimitado1;
        _servicioUnico1 = servicioUnico1;
    }

    // Conjunto de acciones para manejar las vistas principales del sitio web
    // Se raliza una peticion GET para mostrar la vista
    // Indicamo que retornamos una vista con el nombre index_()
    // al tener otro nombre la vista debemos especificarlo en el return View("nombreVista")

    // Realizamos la creacion de un objeto Persona
    // Enviamos el objeto Persona a la vista para ser mostrado
    public IActionResult Index()
    {
        _logger.LogInformation("Ejecutando la acción Index del HomeController, mensaje del log...");
        var proyectos = _proyectosRepo.ObtenerProyectos().Take(3).ToList(); 
        // Seteamos el valor de cada servicio en un objeto EjemploNewGuid para mostrar los diferentes Guid generados por cada servicio 
        var guidViewModel = new EjemploNewGuid()
        {
            Transitorio = _servicioTransitorio.ObtenerGuid,
            Delimitado = _servicioDelimitado.ObtenerGuid,
            Unico = _servicioUnico.ObtenerGuid
        };

        var guidViewModel2 = new EjemploNewGuid()
        {
            Transitorio = _servicioTransitorio1.ObtenerGuid,
            Delimitado = _servicioDelimitado1.ObtenerGuid,
            Unico = _servicioUnico1.ObtenerGuid
        };

        // Creamos un objeto HomeIndexViewModel para enviar a la vista, este objeto contiene la lista de proyectos y el objeto EjemploNewGuid con los Guid generados por cada servicio
        var modelo = new HomeIndexViewModel()
        {
            Proyectos = proyectos,
            EjemploNewGuid_1 = guidViewModel,
            EjemploNewGuid_2 = guidViewModel2 
        };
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
