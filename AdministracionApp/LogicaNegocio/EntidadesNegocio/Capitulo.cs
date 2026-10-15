using Excepciones;
using LogicaNegocio.InterfacesDominio;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public abstract class Capitulo : IValidable
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El título del capítulo es requerido")]
        [StringLength(100, ErrorMessage = "El título no puede superar los 100 caracteres")]
        public string Titulo { get; set; }
        [Required(ErrorMessage = "El texto del capítulo es requerido")]
        public string Texto { get; set; }

        protected Capitulo() { }

        protected Capitulo(string titulo, string texto)
        {
            Titulo = titulo;
            Texto = texto;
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
