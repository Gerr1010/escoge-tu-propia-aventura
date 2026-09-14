using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio
{
    public class Lectura
    {
        public Usuario Usuario { get; set; }
        public Historia Historia { get; set; }
        public DateTime FechaDeInicio { get; set; }
        public DateTime FechaFinalizacion { get; set; }
        public Final FinalAlcanzado { get; set; }
        public Capitulo CapituloActual { get; set; }

        public Lectura(Usuario usuario, Historia historia, DateTime fechaDeInicio, DateTime fechaFinalizacion, Final finalAlcanzado, Capitulo capituloActual)
        {
            Usuario = usuario;
            Historia = historia;
            FechaDeInicio = fechaDeInicio;
            FechaFinalizacion = fechaFinalizacion;
            FinalAlcanzado = finalAlcanzado;
            CapituloActual = capituloActual;
        }

        public Lectura() { }
    }
}
