using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio
{
    public class Intermedio : Capitulo
    {
        public List<Opcion> Opciones { get; set; }
        
        public Intermedio(int id, string titulo, string texto, List<Opcion> opciones)
            : base(id, titulo, texto)
        {
            Opciones = opciones;
        }

        public Intermedio() { }
    }
}
