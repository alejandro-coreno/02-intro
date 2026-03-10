using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using _02_intro.Models;

namespace _02_intro.Services
{
    public class ServicioEmailGmail
    {

        private readonly IConfiguration _configuration;
        public ServicioEmailGmail(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task Enviar(ContactoViewModel contacto)
        {
            
        }
    }
}