using _02_intro.Services;


namespace _02_intro.Services
{
    public class ServicioUnico1
    {
        public ServicioUnico1()
        {
            // Generamos un nuevo Guid cada vez que se crea una instancia de ServicioUnico
            ObtenerGuid = Guid.NewGuid();
        }


        // Propiedad que almacena el Guid generado para esta instancia de ServicioUnico
        // el metodo set es privado por lo que solo se puede modificar dentro de la clase ServicioUnico, esto garantiza que el Guid generado no pueda ser modificado desde fuera de la clase
        public Guid ObtenerGuid { get; private set;} 
    }

    public class ServicioDelimitado1
    {
        public ServicioDelimitado1()
        {
            // Generamos un nuevo Guid cada vez que se crea una instancia de ServicioDelimitado
            ObtenerGuid = Guid.NewGuid();
        }


        // Propiedad que almacena el Guid generado para esta instancia de ServicioUnico
        public Guid ObtenerGuid { get; private set;} 
    }


    public class ServicioTransitorio1
    {
        public ServicioTransitorio1()
        {
            // Generamos un nuevo Guid cada vez que se crea una instancia de Servicio Transitorio
            ObtenerGuid = Guid.NewGuid();
        }


        // Propiedad que almacena el Guid generado para esta instancia de ServicioTransitorio
        public Guid ObtenerGuid { get; private set;} 
    }
}