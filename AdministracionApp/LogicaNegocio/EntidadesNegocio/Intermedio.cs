using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Intermedio : Capitulo
    {
        public List<Opcion> Opciones { get; set; }
        
        public Intermedio(string titulo, string texto, Historia historia, List<Opcion> opciones)
            : base(titulo, texto, historia)
        {
            Opciones = opciones;
            Validar();
        }

        public Intermedio() { }
        public override void Validar()
        {
            base.Validar();
        }
    }
}
