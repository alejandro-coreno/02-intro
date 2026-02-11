using _02_intro.Services;


namespace _02_intro.Services
{
    public class ServicioUnico
    {
        public ServicioUnico()
        {
            // Generamos un nuevo Guid cada vez que se crea una instancia de ServicioUnico
            ObtenerGuid = Guid.NewGuid();
        }


        // Propiedad que almacena el Guid generado para esta instancia de ServicioUnico
        private Guid ObtenerGuid { get; set;} 
    }

    public class ServicioDelimitado
    {
        public ServicioDelimitado()
        {
            // Generamos un nuevo Guid cada vez que se crea una instancia de ServicioDelimitado
            ObtenerGuid = Guid.NewGuid();
        }


        // Propiedad que almacena el Guid generado para esta instancia de ServicioUnico
        private Guid ObtenerGuid { get; set;} 
    }


    public class ServicioTransitorio
    {
        public ServicioTransitorio()
        {
            // Generamos un nuevo Guid cada vez que se crea una instancia de Servicio Transitorio
            ObtenerGuid = Guid.NewGuid();
        }


        // Propiedad que almacena el Guid generado para esta instancia de ServicioTransitorio
        private Guid ObtenerGuid { get; set;} 
    }
}