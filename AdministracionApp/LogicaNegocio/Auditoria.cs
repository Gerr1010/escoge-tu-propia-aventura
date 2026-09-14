using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio
{
    public class Auditoria
    {
        public int Id { get; set; }
        public string Accion { get; set; }
        public DateTime Fecha { get; set; }

        public Auditoria(int id, string accion, DateTime fecha)
        {
            Id = id;
            Accion = accion;
            Fecha = fecha;
        }

        public Auditoria() { }
    }
}
