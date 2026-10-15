using Excepciones;
using LogicaNegocio.InterfacesDominio;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Opcion : IValidable
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El texto de la opción es requerido")]
        [StringLength(200, ErrorMessage = "El texto no puede superar los 200 caracteres")]
        public string Texto { get; set; }
        public Intermedio CapituloOrigen { get; set; }
        public Capitulo CapituloDestino { get; set; }

        public Opcion(string texto, Intermedio capituloOrigen, Capitulo capituloDestino)
        {
            Texto = texto;
            CapituloOrigen = capituloOrigen;
            CapituloDestino = capituloDestino;
            Validar();
        }

        public Opcion() { }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Texto))
                throw new OpcionInvalidaException("El texto de la opción es requerido");

            if (CapituloDestino == null)
                throw new OpcionInvalidaException("La opción debe tener un capítulo destino");
        }
    }
}
