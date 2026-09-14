using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio
{
    public abstract class Capitulo
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Texto { get; set; }

        public Capitulo() { }

        public Capitulo(int id, string titulo, string texto)
        {
            Id = id;
            Titulo = titulo;
            Texto = texto;
        }
    }
}
