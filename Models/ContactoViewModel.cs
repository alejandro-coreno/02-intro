using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _02_intro.Models
{
    public class ContactoViewModel
    {
        public required string Nombre { get; set;}

        public required string Email { get; set;}

        public required string Comentario {get; set;}
    }
}