using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio
{
    public class Opcion
    {
        public string Texto { get; set; }
        public Capitulo CapituloDestino { get; set; }

        public Opcion(string texto, Capitulo capituloDestino)
        {
            Texto = texto;
            CapituloDestino = capituloDestino;
        }

        public Opcion() { }
    }
}
