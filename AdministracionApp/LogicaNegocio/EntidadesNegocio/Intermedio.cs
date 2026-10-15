using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Intermedio : Capitulo
    {
        public List<Opcion> Opciones { get; set; } = new List<Opcion>();

        public Intermedio(string titulo, string texto)
            : base(titulo, texto)
        {
            Validar();
        }

        public Intermedio() { }
        public override void Validar()
        {
            base.Validar();
        }
    }
}
