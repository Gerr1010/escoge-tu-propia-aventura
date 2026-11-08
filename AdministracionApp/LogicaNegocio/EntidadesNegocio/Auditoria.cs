using Excepciones;
using LogicaNegocio.InterfacesDominio;
using System;
using System.ComponentModel.DataAnnotations;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Auditoria : IValidable
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La acción es requerida")]
        [StringLength(300, ErrorMessage = "La acción no puede superar los 300 caracteres")]
        public string Accion { get; set; }

        public DateTime Fecha { get; set; }
        public Usuario Administrador { get; set; }
        public Historia? Historia { get; set; } //nullable por las auditorias de acciones sobre capitulos

        public Auditoria(string accion, Usuario administrador, Historia? historia)
        {
            Accion = accion;
            Fecha = DateTime.Now;
            Administrador = administrador;
            Historia = historia;
            Validar();
        }

        public Auditoria() { }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Accion))
                throw new AuditoriaInvalidaException("La acción es requerida");

            if (Administrador == null)
                throw new AuditoriaInvalidaException("El administrador es requerido");
        }
    }
}