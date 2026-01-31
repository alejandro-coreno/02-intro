#region Modelo ENTIDAD HOMEINDEXVIEWMODEL

// Este modelo se utiliza para pasar datos a la vista Index del HomeController
// Contiene una lista de proyectos para mostrar en la vista principal
#endregion

namespace _02_intro.Models
{
    public class HomeIndexViewModel
    {
        public required IEnumerable<Proyecto> Proyectos { get; set; }
    }
}