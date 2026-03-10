using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using _02_intro.Models;
using _02_intro.Services.Repository;
using _02_intro.Services;

namespace _02_intro.Controllers
{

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

        private readonly IConfiguration _configuration;

        // Constructor del controlador que recibe el logger y el repositorio de proyectos
        // Asignamos los parametros a las variables privadas
        public HomeController(ILogger<HomeController> logger, IProyectoRepo proyectosRepo, ServicioTransitorio1 servicioTransitorio, ServicioDelimitado1 servicioDelimitado, ServicioUnico1 servicioUnico, ServicioTransitorio1 servicioTransitorio1, ServicioDelimitado1 servicioDelimitado1, ServicioUnico1 servicioUnico1, IConfiguration configuration)
        {
            _logger = logger;
            _proyectosRepo = proyectosRepo;
            _servicioTransitorio = servicioTransitorio;
            _servicioDelimitado = servicioDelimitado;
            _servicioUnico = servicioUnico;

            _servicioTransitorio1 = servicioTransitorio1;
            _servicioDelimitado1 = servicioDelimitado1;
            _servicioUnico1 = servicioUnico1;

            _configuration = configuration;
        }

        // Conjunto de acciones para manejar las vistas principales del sitio web
        // Se raliza una peticion GET para mostrar la vista
        // Indicamo que retornamos una vista con el nombre index_()
        // al tener otro nombre la vista debemos especificarlo en el return View("nombreVista")

        // Realizamos la creacion de un objeto Persona
        // Enviamos el objeto Persona a la vista para ser mostrado
        public IActionResult Index()
        {

             // Accedemos a la valores de la interface atraves de la configuracion
            var valor1 = _configuration.GetValue<string>("Nombre");

            // Log para mostrar un mensaje en la consola cada vez que se ejecute la acción Index del HomeController

            _logger.LogTrace("Ejecutando la acción Index del HomeController, mensaje de traza del log...");

            _logger.LogDebug("Ejecutando la acción Index del HomeController, mensaje de depuración del log...");

            _logger.LogInformation("Ejecutando la acción Index del HomeController, mensaje del log..." + valor1);

            _logger.LogWarning("Ejecutando la acción Index del HomeController, mensaje de advertencia del log...");


            _logger.LogError("Ejecutando la acción Index del HomeController, mensaje de error del log...");


            _logger.LogCritical("Ejecutando la acción Index del HomeController, mensaje crítico del log...");

            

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


        // Realizamos la peticion GET para mostrar la vista de proyectos
        // Obtenemos la lista de proyectos desde el repositorio de proyectos a traves del
        // metodo ObtenerProyectos() y la asignamos a una variable modelo
        // Retornamos la vista de proyectos enviando el modelo con la lista de proyectos para
        public IActionResult Proyectos()
        {

            var modelo = _proyectosRepo.ObtenerProyectos();
            return View(modelo);
        }

        public IActionResult Contacto()
        {
            return View();
        }

        // Indicamos que esta acción maneja las peticiones POST de la vista de contacto
        [HttpPost]
        public IActionResult Contacto(ContactoViewModel contactoViewModel)
        {
            return RedirectToAction("Gracias");
        }


        public IActionResult Gracias()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

// con los stados