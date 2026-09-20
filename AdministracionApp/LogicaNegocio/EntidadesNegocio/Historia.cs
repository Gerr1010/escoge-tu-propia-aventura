using Excepciones;
using LogicaNegocio.InterfacesDominio;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Historia : IValidable
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Sinopsis { get; set; }
        public Estado Estado { get; set; }
        public Capitulo CapituloInicial { get; set; }
        public List<Categoria> Categorias { get; set; }
        public List<Capitulo> Capitulos { get; set; }

        public Historia(string titulo, string sinopsis, List<Categoria> categorias, Capitulo capituloInicial)
        {
            Titulo = titulo;
            Sinopsis = sinopsis;
            Estado = Estado.Borrador;
            CapituloInicial = capituloInicial;
            Categorias = categorias;
            Capitulos = new List<Capitulo>();
        }

        public Historia() { }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Titulo))
                throw new HistoriaInvalidaException("El título de la historia es requerido");

            if (string.IsNullOrWhiteSpace(Sinopsis))
                throw new HistoriaInvalidaException("La sinopsis de la historia es requerida");

            if (Categorias == null || !Categorias.Any())
                throw new HistoriaInvalidaException("La historia debe tener al menos una categoría");
        }
    }
}
