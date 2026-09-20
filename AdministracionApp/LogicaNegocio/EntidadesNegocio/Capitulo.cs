using Excepciones;
using LogicaNegocio.InterfacesDominio;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public abstract class Capitulo : IValidable
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Texto { get; set; }
        public Historia Historia { get; set; }

        protected Capitulo() { }

        protected Capitulo(string titulo, string texto, Historia historia)
        {
            Titulo = titulo;
            Texto = texto;
            Historia = historia;
        }

        public virtual void Validar()
        {
            if (string.IsNullOrWhiteSpace(Titulo))
                throw new CapituloInvalidoException("El título del capítulo es requerido");

            if (string.IsNullOrWhiteSpace(Texto))
                throw new CapituloInvalidoException("El texto del capítulo es requerido");
        }
    }
}
