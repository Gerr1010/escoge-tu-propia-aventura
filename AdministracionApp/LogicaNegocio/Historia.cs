using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio
{
    public class Historia
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Sinopsis { get; set; }
        public List<Categoria> Categorias { get; set; }
        public Capitulo CapituloInicial { get; set; }
        public Estado Estado { get; set; }

        public Historia(int id, string titulo, string sinopsis, List<Categoria> categorias, Capitulo capituloInicial, Estado estado)
        {
            Id = id;
            Titulo = titulo;
            Sinopsis = sinopsis;
            Categorias = categorias;
            CapituloInicial = capituloInicial;
            Estado = estado;
        }

        public Historia() { }
    }
}
