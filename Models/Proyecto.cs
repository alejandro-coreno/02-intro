
#region MODELO ENTIDAD PROYECTO

// Definimos el namespace donde se encuentra el modelo
// Definimos la clase Proyecto
// Agregamos las propiedades Titulo, Descripcion y ImageUrl, link 
#endregion

namespace _02_intro.Models
{
    public class Proyecto
    {
        public required string Titulo { get; set; } = string.Empty;
        public required string Descripcion { get; set; } = string.Empty;
        public required string ImageUrl { get; set; } = string.Empty;
        public required string Link { get; set; } = string.Empty;
    }
}