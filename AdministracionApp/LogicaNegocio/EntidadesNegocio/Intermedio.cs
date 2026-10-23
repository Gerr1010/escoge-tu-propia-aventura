using Excepciones;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Intermedio : Capitulo
    {
        public List<Opcion> Opciones { get; set; }

        public Intermedio(string titulo, string texto)
            : base(titulo, texto)
        {
            Opciones = new List<Opcion>();
            Validar();
        }

        public Intermedio()
        {
            Opciones = new List<Opcion>();
        }

        public void AgregarOpcion(Opcion opcion)
        {
            if (opcion == null)
            {
                throw new CapituloInvalidoException("La opción no puede ser nula");
            }
            Opciones.Add(opcion);
        }

        public override void Validar()
        {
            base.Validar();
        }
    }
}