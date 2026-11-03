using Excepciones;
using LogicaNegocio.InterfacesDominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Lectura : IValidable
    {
        public int Id { get; set; }
        public Usuario Usuario { get; set; }
        public Historia Historia { get; set; }
        public DateTime FechaDeInicio { get; set; }
        public DateTime? FechaFinalizacion { get; set; }
        public Final FinalAlcanzado { get; set; }
        public Capitulo CapituloActual { get; set; }

        public Lectura(Usuario usuario, Historia historia, Capitulo capituloActual)
        {
            Usuario = usuario;
            Historia = historia;
            FechaDeInicio = DateTime.Now;
            CapituloActual = capituloActual;
        }

        public Lectura() { }

        public void Avanzar(int idOpcion)
        {
            if (FechaFinalizacion != null)
            {
                throw new LecturaInvalidaException("La lectura ya terminó, hay que iniciar una nueva");
            }

            if (CapituloActual is Intermedio intermedio)
            {
                Opcion opcion = intermedio.Opciones.FirstOrDefault(o => o.Id == idOpcion);
                if (opcion == null)
                {
                    throw new LecturaInvalidaException("La opción no corresponde al capítulo actual");
                }

                CapituloActual = opcion.CapituloDestino;

                if (CapituloActual is Final final)
                {
                    final.IncrementarContador();
                    FinalAlcanzado = final;
                    FechaFinalizacion = DateTime.Now;
                }
            }
        }

        public void Validar()
        {
        }
    }
}