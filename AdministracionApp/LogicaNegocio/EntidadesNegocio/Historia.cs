using Excepciones;
using LogicaNegocio.Enums;
using LogicaNegocio.InterfacesRepositorio;
using LogicaNegocio.InterfacesDominio;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Historia : IValidable
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El título es requerido")]
        [StringLength(100, ErrorMessage = "El título no puede superar los 100 caracteres")]
        public string Titulo { get; set; }
        [Required(ErrorMessage = "La sinopsis es requerida")]
        [StringLength(500, ErrorMessage = "La sinopsis no puede superar los 500 caracteres")]
        public string Sinopsis { get; set; }
        public Estado Estado { get; set; }
        public Intermedio CapituloInicial { get; set; }
        public List<Categoria> Categorias { get; set; }

        public Historia() { }

        public Historia(string titulo, string sinopsis, List<Categoria> categorias, string tituloCapituloInicial, string textoCapituloInicial)
        {
            Titulo = titulo;
            Sinopsis = sinopsis;
            Categorias = categorias;
            Estado = Estado.Borrador;

            Intermedio capituloInicial = new Intermedio(tituloCapituloInicial, textoCapituloInicial);
            CapituloInicial = capituloInicial;

            Validar();
        }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Titulo))
                throw new HistoriaInvalidaException("El título de la historia es requerido");

            if (string.IsNullOrWhiteSpace(Sinopsis))
                throw new HistoriaInvalidaException("La sinopsis de la historia es requerida");

            if (Categorias == null || !Categorias.Any())
                throw new HistoriaInvalidaException("La historia debe tener al menos una categoría");

            if (CapituloInicial == null)
                throw new HistoriaInvalidaException("La historia debe tener un capítulo inicial");
        }

        public void ValidarEstructura()
        {
            List<Capitulo> visitados = new List<Capitulo>();
            Recorrer(CapituloInicial, visitados);

            foreach (Capitulo capitulo in visitados)
            {
                if (capitulo is Intermedio intermedio && intermedio.Opciones.Count == 0)
                {
                    throw new HistoriaInvalidaException("No se puede publicar la historia: el capítulo '" + intermedio.Titulo + "' no tiene opciones");
                }
            }
        }

        private void Recorrer(Capitulo capitulo, List<Capitulo> visitados)
        {
            if (visitados.Contains(capitulo))
            {
                return;
            }

            visitados.Add(capitulo);

            if (capitulo is Intermedio intermedio)
            {
                foreach (Opcion opcion in intermedio.Opciones)
                {
                    Recorrer(opcion.CapituloDestino, visitados);
                }
            }
        }

        public List<Final> ObtenerFinales()
        {
            List<Capitulo> visitados = new List<Capitulo>();
            Recorrer(CapituloInicial, visitados);
            return visitados.OfType<Final>().ToList();
        }

        public List<Capitulo> ObtenerCapitulos()
        {
            List<Capitulo> visitados = new List<Capitulo>();
            Recorrer(CapituloInicial, visitados);
            return visitados;
        }
    }
}