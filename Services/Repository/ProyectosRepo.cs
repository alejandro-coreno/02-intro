

using _02_intro.Models;
using _02_intro.Services.Repository;

namespace _02_intro.Services
{
    // Esta clase puede ser utilizada para manejar operaciones relacionadas con proyectos
    // como obtener, agregar, actualizar o eliminar proyectos desde una fuente de datos

    public class ProyectosRepo : IProyectoRepo{
        

        public List<Proyecto> ObtenerProyectos()
        {
            return new List<Proyecto>()
            {
                new Proyecto()
                {
                    Titulo = "Proyecto 1",
                    Descripcion = "Aplicacion de tareas",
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
                    Descripcion = "Red social para programadores",
                    ImageUrl = "/img/proyecto1.webp",
                    Link = "www.google.com"
                },
                new Proyecto()
                {
                    Titulo = "Proyecto 4",
                    Descripcion = "Sitio web para restaurante",
                    ImageUrl = "/img/proyecto1.webp",
                    Link = "www.google.com"
                }
            };
        }
    }
};