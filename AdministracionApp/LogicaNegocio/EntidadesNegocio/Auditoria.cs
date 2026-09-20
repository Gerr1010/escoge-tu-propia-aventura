using LogicaNegocio.InterfacesDominio;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Auditoria : IValidable
    {
        public int Id { get; set; }
        public string Accion { get; set; }
        public DateTime Fecha { get; set; }
        public Usuario Administrador { get; set; }
        public Historia Historia { get; set; }

        public Auditoria(string accion, Usuario administrador, Historia historia)
        {
            Accion = accion;
            Fecha = DateTime.Now;
            Administrador = administrador;
            Historia = historia;
        }

        public Auditoria() { }

        public void Validar()
        {
        }
    }
}
