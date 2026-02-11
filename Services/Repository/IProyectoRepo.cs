using _02_intro.Models;

namespace _02_intro.Services.Repository
{
    // Esta interfaz define los métodos que un repositorio de proyectos debe implementar
    // Esto permite una mayor flexibilidad y facilita la implementación de diferentes fuentes de datos
    public interface IProyectoRepo
    {
        List<Proyecto> ObtenerProyectos();
    }
}